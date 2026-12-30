namespace TruckTrack.Core.DTOs.Auth
{

    // Response payload returned upon successful login, containing the JWT token.
    public record AuthResponseDto(
    string Token,
    string FullName,
    string Email,
    string Role,
    bool MustChangePassword
        );
}
