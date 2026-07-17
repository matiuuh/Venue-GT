using ReservationsService.Api.Models;

namespace ReservationsService.Api.Dtos;

public class ReservationResponse
{
    public Guid Id { get; set; }
    public Guid VenueId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public ReservationStatus Status { get; set; }
    public decimal PricePerHour { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public static ReservationResponse FromEntity(Reservation reservation) => new()
    {
        Id = reservation.Id,
        VenueId = reservation.VenueId,
        UserId = reservation.UserId,
        StartTime = reservation.StartTime,
        EndTime = reservation.EndTime,
        Status = reservation.Status,
        PricePerHour = reservation.PricePerHour,
        TotalPrice = reservation.TotalPrice,
        CreatedAt = reservation.CreatedAt,
        UpdatedAt = reservation.UpdatedAt,
    };
}
