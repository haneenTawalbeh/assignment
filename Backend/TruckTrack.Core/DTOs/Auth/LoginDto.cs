namespace TruckTrack.Core.DTOs.Auth
{

    // Request payload for user authentication (FR-02).
    public record LoginDto(
    string Email,
    string Password
        );
}
