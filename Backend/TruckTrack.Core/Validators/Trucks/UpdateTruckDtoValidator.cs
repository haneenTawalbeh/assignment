using FluentValidation;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validators.Trucks;

public class UpdateTruckDtoValidator : AbstractValidator<UpdateTruckDto>
{
    public UpdateTruckDtoValidator()
    {
        RuleFor(x => x.PlateNumber)
            .NotEmpty().WithMessage("Plate number is required.")
            .MaximumLength(20).WithMessage("Plate number must not exceed 20 characters.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required.")
            .MaximumLength(100).WithMessage("Model must not exceed 100 characters.");

        RuleFor(x => x.CapacityTons)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0 tons.");

        RuleFor(x => x.Status)
        .Cascade(CascadeMode.Stop)
        .NotNull().WithMessage("Truck status is required.")
        .IsInEnum().WithMessage("Truck status is not valid.");

        RuleFor(x => x.PhotoUrl).Must(url => string.IsNullOrWhiteSpace(url) ||
                 (Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) &&
                  (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
        .WithMessage("Truck photo URL must be a valid absolute URL starting with 'http://' or 'https://'.");

    }
}