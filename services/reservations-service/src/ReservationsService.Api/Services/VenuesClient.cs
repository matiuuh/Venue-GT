using System.Net;
using System.Net.Http.Json;
using ReservationsService.Api.Dtos;

namespace ReservationsService.Api.Services;

public class VenuesClient(HttpClient http) : IVenuesClient
{
    public async Task<VenueDto?> GetVenueAsync(Guid venueId, CancellationToken ct)
    {
        var response = await http.GetAsync($"/api/venues/{venueId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<VenueDto>(cancellationToken: ct);
    }
}
