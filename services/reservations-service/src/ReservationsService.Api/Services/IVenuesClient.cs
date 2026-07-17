using ReservationsService.Api.Dtos;

namespace ReservationsService.Api.Services;

public interface IVenuesClient
{
    Task<VenueDto?> GetVenueAsync(Guid venueId, CancellationToken ct);
}
