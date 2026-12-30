using FluentValidation;
using TruckTrack.Core.DTOs.Tracking;

namespace TruckTrack.Core.Validators.Tracking
{
    public class LocationPingRequestDtoValidator : AbstractValidator<LocationPingRequestDto>
    {
        public LocationPingRequestDtoValidator()
        {
            RuleFor(x => x.TripId)
                .GreaterThan(0)
                .WithMessage("TripId must be greater than 0.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x.SpeedKmh)
                .GreaterThanOrEqualTo(0)
                .WithMessage("SpeedKmh must be greater than or equal to 0.");
        }
    }
}