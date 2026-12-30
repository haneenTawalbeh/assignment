using FluentValidation;
using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Validators.Trips;

public class AssignTripDtoValidator : AbstractValidator<AssignTripDto>
{
    public AssignTripDtoValidator()
    {
        RuleFor(x => x.TruckId)
            .GreaterThan(0).WithMessage("TruckId must be greater than 0.");

        RuleFor(x => x.DriverId)
            .GreaterThan(0).WithMessage("DriverId must be greater than 0.");
    }
}
