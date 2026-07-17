namespace ReservationsService.Api.Dtos;

public class CreateReservationRequest
{
    public Guid VenueId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
}
