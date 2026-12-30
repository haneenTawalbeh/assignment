namespace TruckTrack.Core.DTOs.Auth;

/// <summary>
/// Request payload for public customer registration in the individual assignment.
/// </summary>
public sealed record RegisterCustomerDto(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? PhoneNumber = null
);