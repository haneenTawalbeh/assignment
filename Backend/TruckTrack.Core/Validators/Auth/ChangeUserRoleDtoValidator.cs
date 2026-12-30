using FluentValidation;
using TruckTrack.Core.DTOs.Auth;

namespace TruckTrack.Core.Validators.Auth;

public class ChangeUserRoleDtoValidator : AbstractValidator<ChangeUserRoleDto>
{
    public ChangeUserRoleDtoValidator()
    {
        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid role type.");
    }
}
