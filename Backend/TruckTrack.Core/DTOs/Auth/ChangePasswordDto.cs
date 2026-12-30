namespace TruckTrack.Core.DTOs.Auth
{
    // Request payload for updating a user's password, enforced on first login (FR-01).
    public record ChangePasswordDto(
        string CurrentPassword,
        string NewPassword
        );
}
