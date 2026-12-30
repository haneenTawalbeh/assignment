using FluentValidation;
using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Validators.Auth;

public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
{
    public RegisterUserDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid role type.");

        RuleFor(x => x.TemporaryPassword)
            .NotEmpty().WithMessage("Temporary password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.LicenceNumber)
            .NotEmpty().When(x => x.Role == RoleType.Driver)
            .WithMessage("Licence number is required for drivers.")
            .MaximumLength(50).WithMessage("Licence number must not exceed 50 characters.");

        RuleFor(x => x.LicenceExpiry)
            .NotNull().When(x => x.Role == RoleType.Driver)
            .WithMessage("Licence expiry date is required for drivers.")
            .GreaterThan(_ => DateTime.UtcNow).When(x => x.LicenceExpiry.HasValue)
            .WithMessage("Licence expiry date must be in the future.");
    }
}                        

