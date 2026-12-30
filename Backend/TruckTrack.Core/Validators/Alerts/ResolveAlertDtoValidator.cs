using FluentValidation;
using TruckTrack.Core.DTOs.Alerts;

namespace TruckTrack.Core.Validators.Alerts;

public class ResolveAlertDtoValidator : AbstractValidator<ResolveAlertDto>
{
    public ResolveAlertDtoValidator()
    {
        RuleFor(x => x.ResolutionNote)
            .NotEmpty().WithMessage("Resolution note is required.")
            .MaximumLength(500).WithMessage("Resolution note must not exceed 500 characters.");
    }
}
