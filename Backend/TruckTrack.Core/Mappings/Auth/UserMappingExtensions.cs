using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Auth;

// Covers all 7 Auth DTOs: maps UserProfileDto, AuthResponseDto, RegisterUserDto, and UpdateProfileDto directly,
// while LoginDto, ChangePasswordDto, and ChangeUserRoleDto are consumed as scalar inputs in the service layer.
public static class UserMappingExtensions
{
    public static UserProfileDto ToUserProfileDto(this User user)
    {
        return new UserProfileDto(
            Id: user.Id,
            FullName: user.FullName,
            Email: user.Email,
            PhoneNumber: user.PhoneNumber,
            Role: user.Role?.Name.ToString() ?? string.Empty,
            PhotoUrl: user.PhotoUrl,
            LicenceNumber: user.LicenceNumber,
            LicenceExpiry: user.LicenceExpiry,
            IsActive: user.IsActive
        );
    }

    public static AuthResponseDto ToAuthResponseDto(this User user, string token)
    {
        return new AuthResponseDto(
            Token: token,
            FullName: user.FullName,
            Email: user.Email,
            Role: user.Role?.Name.ToString() ?? string.Empty,
            MustChangePassword: user.MustChangePassword
        );
    }

    public static User ToEntity(this RegisterUserDto dto, int roleId, string passwordHash)
    {
        return new User
        {
            RoleId = roleId,
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            PasswordHash = passwordHash,
            LicenceNumber = dto.LicenceNumber?.Trim(),
            LicenceExpiry = dto.LicenceExpiry,
            IsActive = true,
            MustChangePassword = true // FR-01: Must change password at first login
        };
    }

    public static void ApplyUpdate(this User user, UpdateProfileDto dto)
    {
        user.FullName = dto.FullName.Trim();
        user.PhoneNumber = dto.PhoneNumber.Trim();

        if (dto.LicenceNumber is not null)
            user.LicenceNumber = dto.LicenceNumber.Trim();

        if (dto.LicenceExpiry.HasValue)
            user.LicenceExpiry = dto.LicenceExpiry;
    }
}