using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class CustomerConfiguration:IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Name);

            builder.Property(c => c.Phone).IsRequired().HasMaxLength(30);

            builder.Property(c => c.Email).IsRequired().HasMaxLength(254);
            builder.HasIndex(c => c.Email);

            builder.Property(c => c.IsActive).HasDefaultValue(true);


            builder.HasMany(c => c.Zones).WithOne(z => z.Customer).HasForeignKey(z => z.CustomerId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}