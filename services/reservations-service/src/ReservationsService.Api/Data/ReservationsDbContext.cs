using Microsoft.EntityFrameworkCore;
using ReservationsService.Api.Models;

namespace ReservationsService.Api.Data;

public class ReservationsDbContext(DbContextOptions<ReservationsDbContext> options) : DbContext(options)
{
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Reservations_EndTime_After_StartTime", "[EndTime] > [StartTime]"));

            entity.Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(r => r.PricePerHour).HasColumnType("decimal(10,2)");
            entity.Property(r => r.TotalPrice).HasColumnType("decimal(10,2)");

            entity.HasIndex(r => new { r.VenueId, r.Status, r.StartTime, r.EndTime })
                .HasDatabaseName("IX_Reservations_VenueId_Status_StartTime_EndTime");
        });
    }
}
