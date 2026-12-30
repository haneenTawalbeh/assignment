using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    internal class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Action).IsRequired().HasMaxLength(100);

            builder.Property(a => a.EntityName).IsRequired().HasMaxLength(100);

            builder.Property(a => a.EntityId).IsRequired().HasMaxLength(100);

            builder.Property(a => a.Details).HasMaxLength(1000);

            builder.Property(a => a.Timestamp).IsRequired();


            builder.HasIndex(a => a.Timestamp);
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a =>new { a.EntityName, a.EntityId });

        }
    }
}
