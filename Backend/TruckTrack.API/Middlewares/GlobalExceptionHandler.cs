using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.Exceptions;

namespace TruckTrack.API.Middleware;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title, detail, validationErrors) = exception switch
        {
            ValidationException vex => (
                StatusCodes.Status400BadRequest,
                "Validation Failed",
                "One or more validation errors occurred.",
                vex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
            ),
            BadRequestException ex => (StatusCodes.Status400BadRequest, "Bad Request", ex.Message, null),
            UnAuthorizedException ex => (StatusCodes.Status401Unauthorized, "Unauthorized", ex.Message, null),
            NotFoundException ex => (StatusCodes.Status404NotFound, "Resource not found", ex.Message, null),
            ConflictException ex => (StatusCodes.Status409Conflict, "Conflict", ex.Message, null),
            ForbiddenException ex => (StatusCodes.Status403Forbidden, "Forbidden", ex.Message, null),
            InvalidFileException ex => (StatusCodes.Status400BadRequest, "Invalid file", ex.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", null, null)
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{status}",
            Title = title,
            Status = status,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (validationErrors is not null)
        {
            problem.Extensions["errors"] = validationErrors;
        }

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsJsonAsync(problem, jsonOptions, ct);
        return true;
    }
}