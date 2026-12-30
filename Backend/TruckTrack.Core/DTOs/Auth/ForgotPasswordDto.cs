namespace TruckTrack.Core.DTOs.Auth;

// Request payload to initiate a password reset flow without revealing account existence.
public record ForgotPasswordDto(string Email);