using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class UserCofiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
               .HasMaxLength(150)
               .IsRequired();

            builder.Property(u => u.Email)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            builder.Property(u => u.PasswordHash)
               .IsRequired();

            builder.Property(u => u.PhoneNumber)
                   .HasMaxLength(30);

            builder.Property(u => u.LicenceNumber)
                   .HasMaxLength(50);

            builder.Property(u => u.PhotoUrl)
               .HasMaxLength(500);

            builder.Property(u => u.MustChangePassword)
                   .HasDefaultValue(true);

            builder.Property(u => u.IsActive)
                   .HasDefaultValue(true);

            builder.Property(u => u.CreatedAt)
               .IsRequired();


            // Relationship: Role (1) -> Users (Many)
            builder.HasOne(u => u.Role)
                   .WithMany(r => r.Users)
                   .HasForeignKey(u => u.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
