namespace TruckTrack.Core.DTOs.Auth
{
    // Request payload for users updating their own profile details (FR-05).
    public record UpdateProfileDto(
        string FullName,
        string PhoneNumber,
        string? LicenceNumber = null,
        DateTime? LicenceExpiry = null
        );
}
