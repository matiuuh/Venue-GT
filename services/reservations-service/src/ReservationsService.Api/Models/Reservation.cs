namespace ReservationsService.Api.Models;

public class Reservation
{
    public Guid Id { get; set; }
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.CONFIRMED;

    // Snapshot del precio del salón al momento de reservar, para que cambios
    // futuros en venues-service no alteren reservas ya creadas.
    public decimal PricePerHour { get; set; }
    public decimal TotalPrice { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
