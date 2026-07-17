using System.Text.Json.Serialization;

namespace ReservationsService.Api.Dtos;

public class VenueDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";

    [JsonPropertyName("price_per_hour")]
    public decimal PricePerHour { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }
}
