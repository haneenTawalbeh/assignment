using FluentValidation;
using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Validators.Trips;

public class CancelTripDtoValidator : AbstractValidator<CancelTripDto>
{
    public CancelTripDtoValidator()
    {
        RuleFor(x => x.CancelReason)
            .NotEmpty().WithMessage("Cancel reason is required.")
            .MaximumLength(500).WithMessage("Cancel reason must not exceed 500 characters.");
    }
}