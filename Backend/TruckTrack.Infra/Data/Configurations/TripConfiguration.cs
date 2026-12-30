using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            
            builder.HasKey(t => t.Id);

            // Trip Reference
            builder.Property(t => t.Reference)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(t => t.Reference)
                .IsUnique();

            // Customer details are copied when the trip is created
            // to preserve historical information
            builder.Property(t => t.CustomerName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.CustomerPhone)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(t => t.CustomerEmail)
                .IsRequired()
                .HasMaxLength(254);

            // Trip Dates 
            builder.Property(t => t.PlannedStart)
                .IsRequired();

            builder.Property(t => t.ExpectedArrival)
                .IsRequired();

            // Trip Status: Store the enum as text 
            
            builder.Property(t => t.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            // Random token used for public trip tracking
            builder.Property(t => t.TrackingToken)
                .IsRequired()
                .HasMaxLength(64);

            builder.HasIndex(t => t.TrackingToken)
                .IsUnique();

            // Optional Cancellation Reason
            builder.Property(t => t.CancelReason)
                .HasMaxLength(500);

            // Indexes for filtering and sorting trips (FR-13)
            // Improve query performance when filtering or sorting by these fields
            builder.HasIndex(t => t.Status);

            builder.HasIndex(t => t.PlannedStart);

            builder.HasIndex(t => new { t.CustomerId, t.PlannedStart });

            builder.HasIndex(t => new { t.DriverId, t.PlannedStart });

            builder.HasIndex(t => new { t.TruckId, t.PlannedStart });

            // Indexes to support checking active truck and driver assignments (FR-11)
            builder.HasIndex(t => new { t.TruckId, t.Status });

            builder.HasIndex(t => new { t.DriverId, t.Status });

            // Customer Relationship : Each trip belongs to one customer and a customer can have multiple trips
            builder.HasOne(t => t.Customer)
                .WithMany(c => c.Trips)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Truck Relationship: Each trip can have one assigned truck and a truck can have multiple trips over time
            
            builder.HasOne(t => t.Truck)
                .WithMany(tr => tr.Trips)
                .HasForeignKey(t => t.TruckId)
                .OnDelete(DeleteBehavior.Restrict);

            // Driver Relationship: Each trip can have one assigned driver and a driver can have multiple trips over time

            builder.HasOne(t => t.Driver)
                .WithMany(u => u.Trips)
                .HasForeignKey(t => t.DriverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
