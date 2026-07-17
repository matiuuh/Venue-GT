using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ReservationsService.Api.Data;
using ReservationsService.Api.Exceptions;
using ReservationsService.Api.Models;

namespace ReservationsService.Api.Repositories;

public class ReservationRepository(ReservationsDbContext db) : IReservationRepository
{
    private const int SqlDeadlockVictimErrorNumber = 1205;

    // Único método del código que abre y cierra la transacción de creación:
    // begin -> check de solapamiento (con lock) -> insert -> commit.
    // La llamada a venues-service para validar el salón debe haber ocurrido
    // ANTES de invocar este método - nunca hay una llamada de red con la
    // transacción/lock abiertos.
    public async Task<Reservation> CreateAsync(Reservation reservation, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var connection = db.Database.GetDbConnection();
            await using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction.GetDbTransaction();
            // UPDLOCK,HOLDLOCK: toma el lock desde el SELECT (no solo en el
            // commit) y lo mantiene hasta el final de la transacción, para
            // que una segunda transacción concurrente quede bloqueada acá
            // en vez de competir recién al hacer commit.
            cmd.CommandText = """
                SELECT COUNT(1) FROM Reservations WITH (UPDLOCK, HOLDLOCK)
                WHERE VenueId = @VenueId
                  AND Status <> 'CANCELLED'
                  AND StartTime < @EndTime
                  AND EndTime > @StartTime
                """;
            cmd.Parameters.Add(new SqlParameter("@VenueId", reservation.VenueId));
            cmd.Parameters.Add(new SqlParameter("@StartTime", reservation.StartTime));
            cmd.Parameters.Add(new SqlParameter("@EndTime", reservation.EndTime));

            var overlapCount = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            if (overlapCount > 0)
            {
                await transaction.RollbackAsync(ct);
                throw new ConflictException("El salón ya está reservado en ese horario.");
            }

            db.Reservations.Add(reservation);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return reservation;
        }
        catch (SqlException ex) when (ex.Number == SqlDeadlockVictimErrorNumber)
        {
            await transaction.RollbackAsync(ct);
            throw new ConflictException("Conflicto de concurrencia, intenta nuevamente.");
        }
    }

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Reservations.FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<List<Reservation>> ListAsync(Guid? userId, CancellationToken ct)
    {
        IQueryable<Reservation> query = db.Reservations;
        if (userId is not null)
        {
            query = query.Where(r => r.UserId == userId);
        }
        return query.OrderByDescending(r => r.CreatedAt).ToListAsync(ct);
    }

    public Task UpdateAsync(Reservation reservation, CancellationToken ct)
    {
        reservation.UpdatedAt = DateTimeOffset.UtcNow;
        return db.SaveChangesAsync(ct);
    }
}
