using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class LocationPingConfiguration : IEntityTypeConfiguration<LocationPing>
    {
        public void Configure(EntityTypeBuilder<LocationPing> builder)
        {
            builder.HasKey(lp => lp.Id);

            builder.Property(lp => lp.Latitude)
                   .IsRequired();

            builder.Property(lp => lp.Longitude)
                   .IsRequired();

            builder.Property(lp => lp.SpeedKmh)
                   .IsRequired();

            builder.Property(lp => lp.RecordedAt)
                   .IsRequired();

            // Composite index to optimize fetching latest coordinates and route history per trip
            builder.HasIndex(lp => new { lp.TripId, lp.RecordedAt });

            // Relationship: Trip (1) -> LocationPings (Many)
            builder.HasOne(lp => lp.Trip)
                   .WithMany(t => t.LocationPings)
                   .HasForeignKey(lp => lp.TripId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
