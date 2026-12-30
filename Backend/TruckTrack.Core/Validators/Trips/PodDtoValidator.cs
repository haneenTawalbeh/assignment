using FluentValidation;
using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Validators.Trips;

public class PodDtoValidator : AbstractValidator<ProofOfDeliveryDto>
{
    public PodDtoValidator()
    {
        RuleFor(x => x.TripStopId)
            .GreaterThan(0).WithMessage("TripStopId must be greater than 0.");

        RuleFor(x => x.ReceiverName)
            .NotEmpty().WithMessage("Receiver name is required.")
            .MaximumLength(150).WithMessage("Receiver name must not exceed 150 characters.");
    }
}
