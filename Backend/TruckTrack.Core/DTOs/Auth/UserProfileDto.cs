namespace TruckTrack.Core.DTOs.Auth
{
    // Detailed user profile information returned to the client (FR-05, FR-06).
    public record UserProfileDto(
        int Id,
        string FullName,
        string Email,
        string PhoneNumber,
        string Role,
        string? PhotoUrl,
        string? LicenceNumber,
        DateTime? LicenceExpiry,
        bool IsActive
        );

}
