using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Auth
{

    // Request payload used by an Admin to create a new user account with a temporary password (FR-01).
    public record RegisterUserDto(
        string FullName,
        string Email,
        string PhoneNumber,
        RoleType Role,
        string TemporaryPassword,
        string? LicenceNumber = null,
        DateTime? LicenceExpiry = null
        );
}
