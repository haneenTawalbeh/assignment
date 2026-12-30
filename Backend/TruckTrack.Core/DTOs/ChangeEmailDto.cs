using System.ComponentModel.DataAnnotations;

namespace TruckTrack.Core.DTOs.Auth;

public record ChangeEmailDto(
    [Required, EmailAddress, MaxLength(150)] string Email);