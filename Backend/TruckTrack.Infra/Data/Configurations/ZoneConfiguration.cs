using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {

            builder.ToTable(t => t.HasCheckConstraint("CK_Zones_CustomerOnlyForDelivery",
            """
            ("Type"='Delivery' AND "CustomerId" IS NOT NULL)
            OR
            ("Type" <> 'Delivery' AND "CustomerId" IS NULL)
            """
            ));

            builder.HasKey(z => z.Id);

            builder.Property(z => z.Name).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Type).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(z => z.Type);
            builder.HasIndex(z => z.CustomerId);
            builder.Property(z => z.Latitude);
            builder.Property(z => z.Longitude);
            builder.Property(z => z.RadiusMeters);




        }
    }
}
