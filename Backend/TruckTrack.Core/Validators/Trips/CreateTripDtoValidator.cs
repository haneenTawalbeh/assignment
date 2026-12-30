using FluentValidation;
using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Validators.Trips;

public class CreateTripDtoValidator : AbstractValidator<CreateTripDto>
{
    public CreateTripDtoValidator()
    {
        RuleFor(x => x.Reference)
            .NotEmpty().WithMessage("Trip reference is required.")
            .MaximumLength(50).WithMessage("Reference must not exceed 50 characters.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId must be greater than 0.");

        RuleFor(x => x.CustomerEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail))
            .WithMessage("Invalid customer email format.");

        RuleFor(x => x.ExpectedArrival)
            .GreaterThan(x => x.PlannedStart)
            .WithMessage("Expected arrival must be after planned start.");

        RuleFor(x => x.ZoneIds)
            .NotEmpty().WithMessage("At least one zone is required.")
            .Must(ids => ids != null && ids.All(id => id > 0))
            .WithMessage("All ZoneIds must be greater than 0.");

        RuleFor(x => x.CustomerName)
            .MaximumLength(150).When(x => !string.IsNullOrWhiteSpace(x.CustomerName))
            .WithMessage("Customer name must not exceed 150 characters.");

        RuleFor(x => x.CustomerPhone)
            .MaximumLength(20).When(x => !string.IsNullOrWhiteSpace(x.CustomerPhone))
            .WithMessage("Customer phone must not exceed 20 characters.");
    }
}
