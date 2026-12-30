using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class AlertConfiguration : IEntityTypeConfiguration<Alert>
    {
        public void Configure(EntityTypeBuilder<Alert> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Message)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(a => a.Status)
                   .HasDefaultValue(AlertStatus.Open);

            builder.Property(a => a.CreatedAt)
                   .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(a => a.Trip)
                   .WithMany(t => t.Alerts)
                   .HasForeignKey(a => a.TripId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.HandledBy)
                   .WithMany()
                   .HasForeignKey(a => a.HandledById)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}