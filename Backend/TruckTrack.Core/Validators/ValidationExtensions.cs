using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace TruckTrack.Core.Validators;

public static class ValidationExtensions
{
    // Registers all FluentValidation validators from TruckTrack.Core assembly automatically
    public static IServiceCollection AddCoreValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ValidationExtensions).Assembly);
        return services;
    }

    // Helper method to validate a DTO inside any Service and throw ValidationException on failure
    public static async Task ValidateAndThrowAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);

        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }
}