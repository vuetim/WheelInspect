using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Exceptions;
using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Api.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            StaffValidationException => StatusCodes.Status400BadRequest,
            DomainException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError

        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception occurred.");
        }

        await Results.Problem(
            statusCode: statusCode,
           detail: exception switch
           {
               DbUpdateConcurrencyException =>
                   "The record changed during this request. Reload it and try again.",
               _ when statusCode == 500 => "An unexpected error occurred.",
               _ => exception.Message
           }
        ).ExecuteAsync(httpContext);

        return true;
    }
}