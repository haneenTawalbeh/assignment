using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validators.Zones;

public class UpdateZoneDtoValidator : AbstractValidator<UpdateZoneDto>
{
    public UpdateZoneDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name must not exceed 100 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid zone type.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0).WithMessage("Radius must be greater than 0 meters.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).When(x => x.CustomerId.HasValue)
            .WithMessage("CustomerId must be greater than 0.");
    }
}
