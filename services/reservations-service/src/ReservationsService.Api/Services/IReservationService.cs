using ReservationsService.Api.Dtos;

namespace ReservationsService.Api.Services;

public interface IReservationService
{
    Task<ReservationResponse> CreateReservationAsync(Guid userId, CreateReservationRequest request, CancellationToken ct);
    Task<ReservationResponse> GetByIdAsync(Guid id, Guid currentUserId, string role, CancellationToken ct);
    Task<List<ReservationResponse>> ListAsync(Guid currentUserId, string role, CancellationToken ct);
    Task<ReservationResponse> CancelAsync(Guid id, Guid currentUserId, string role, CancellationToken ct);
}
