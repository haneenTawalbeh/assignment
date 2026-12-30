namespace TruckTrack.Core.DTOs.Auth;

// Request payload to complete a password reset using the email and single-use reset token.
public record ResetPasswordDto(
    string Email,
    string Token,
    string NewPassword
);