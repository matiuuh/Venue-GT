using ReservationsService.Api.Dtos;
using ReservationsService.Api.Exceptions;
using ReservationsService.Api.Models;
using ReservationsService.Api.Repositories;

namespace ReservationsService.Api.Services;

public class ReservationService(IReservationRepository repository, IVenuesClient venuesClient) : IReservationService
{
    private const string AdminRole = "ADMIN";

    public async Task<ReservationResponse> CreateReservationAsync(Guid userId, CreateReservationRequest request, CancellationToken ct)
    {
        if (request.EndTime <= request.StartTime)
        {
            throw new ValidationException("La hora de fin debe ser posterior a la hora de inicio.");
        }

        // La llamada a venues-service ocurre ANTES de abrir cualquier
        // transacción de base de datos: mantener una transacción/lock
        // abierto mientras se espera una llamada de red a otro
        // microservicio es un anti-patrón (tiempo de lock no acotado).
        var venue = await venuesClient.GetVenueAsync(request.VenueId, ct)
            ?? throw new NotFoundException("Salón no encontrado");

        if (!venue.IsActive)
        {
            throw new ValidationException("El salón no está activo");
        }

        var durationHours = (decimal)(request.EndTime - request.StartTime).TotalHours;
        var now = DateTimeOffset.UtcNow;

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            VenueId = request.VenueId,
            UserId = userId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = ReservationStatus.CONFIRMED,
            PricePerHour = venue.PricePerHour,
            TotalPrice = Math.Round(venue.PricePerHour * durationHours, 2),
            CreatedAt = now,
            UpdatedAt = now,
        };

        var created = await repository.CreateAsync(reservation, ct);
        return ReservationResponse.FromEntity(created);
    }

    public async Task<ReservationResponse> GetByIdAsync(Guid id, Guid currentUserId, string role, CancellationToken ct)
    {
        var reservation = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Reserva no encontrada");

        EnsureOwnerOrAdmin(reservation, currentUserId, role);
        return ReservationResponse.FromEntity(reservation);
    }

    public async Task<List<ReservationResponse>> ListAsync(Guid currentUserId, string role, CancellationToken ct)
    {
        var userFilter = role == AdminRole ? null : (Guid?)currentUserId;
        var reservations = await repository.ListAsync(userFilter, ct);
        return reservations.Select(ReservationResponse.FromEntity).ToList();
    }

    public async Task<ReservationResponse> CancelAsync(Guid id, Guid currentUserId, string role, CancellationToken ct)
    {
        var reservation = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Reserva no encontrada");

        EnsureOwnerOrAdmin(reservation, currentUserId, role);

        if (reservation.Status == ReservationStatus.CANCELLED)
        {
            throw new ValidationException("La reserva ya está cancelada");
        }

        reservation.Status = ReservationStatus.CANCELLED;
        await repository.UpdateAsync(reservation, ct);
        return ReservationResponse.FromEntity(reservation);
    }

    private static void EnsureOwnerOrAdmin(Reservation reservation, Guid currentUserId, string role)
    {
        if (role != AdminRole && reservation.UserId != currentUserId)
        {
            throw new ForbiddenException("No tienes permisos para realizar esta acción");
        }
    }
}
