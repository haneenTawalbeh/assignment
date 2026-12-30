using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TripStopConfigurations : IEntityTypeConfiguration<TripStop>
    {
        public void Configure(EntityTypeBuilder<TripStop> builder)
        {
            
            builder.HasKey(ts => ts.Id);

            // Stop Order
            builder.Property(ts => ts.Sequence)
                .IsRequired();

            // Prevent duplicate stop order within the same trip
            builder.HasIndex(ts => new { ts.TripId, ts.Sequence })
                .IsUnique();

            // Proof of Delivery:  receiver name and photo URL
            builder.Property(ts => ts.ReceiverName)
                .HasMaxLength(150);

            builder.Property(ts => ts.PodPhotoUrl)
                .HasMaxLength(500);

            // Trip Relationship: One trip can have multiple stops

            builder.HasOne(ts => ts.Trip)
                .WithMany(t => t.TripStops)
                .HasForeignKey(ts => ts.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            // Zone Relationship: One zone can be used in multiple trip stops

            builder.HasOne(ts => ts.Zone)
                .WithMany(z => z.TripStops)
                .HasForeignKey(ts => ts.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
