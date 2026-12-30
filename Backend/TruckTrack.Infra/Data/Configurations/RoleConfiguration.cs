using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

            builder.HasIndex(r => r.Name)
               .IsUnique();

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Role { Id = 1, Name = RoleType.Admin, CreatedAt = seedDate },
                new Role { Id = 2, Name = RoleType.Dispatcher, CreatedAt = seedDate },
                new Role { Id = 3, Name = RoleType.Driver, CreatedAt = seedDate },
                new Role { Id = 4, Name = RoleType.Customer, CreatedAt = seedDate }
            );
        }
    }
}