using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TruckConfiguration:IEntityTypeConfiguration<Truck>
    {
        public void Configure(EntityTypeBuilder<Truck> builder) {

            builder.HasKey(t => t.Id);

            builder.Property(t => t.PlateNumber).IsRequired().HasMaxLength(20);
            builder.HasIndex(t => t.PlateNumber).IsUnique();

            builder.Property(t => t.Model).IsRequired().HasMaxLength(100);
            builder.Property(t => t.CapacityTons).HasPrecision(8, 2);

            builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(t => t.Status);
            builder.Property(t => t.PhotoUrl).HasMaxLength(500);

        }
    }
}
