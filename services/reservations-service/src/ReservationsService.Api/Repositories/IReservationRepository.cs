using ReservationsService.Api.Models;

namespace ReservationsService.Api.Repositories;

public interface IReservationRepository
{
    Task<Reservation> CreateAsync(Reservation reservation, CancellationToken ct);
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<List<Reservation>> ListAsync(Guid? userId, CancellationToken ct);
    Task UpdateAsync(Reservation reservation, CancellationToken ct);
}
