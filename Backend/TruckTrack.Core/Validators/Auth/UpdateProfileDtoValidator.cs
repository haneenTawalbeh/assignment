using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Auth;

namespace TruckTrack.Core.Validators.Auth
{
    public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(30).WithMessage("Phone number must not exceed 30 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
        }
    }
}
