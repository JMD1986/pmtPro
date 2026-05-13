using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Practice.Api;

public sealed class GlobalExceptionHandler(IWebHostEnvironment env, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Request failed: {Path}", httpContext.Request.Path);

        var (statusCode, title, detail) = MapException(exception, env.IsDevelopment());

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            },
            cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string? Detail) MapException(Exception exception, bool isDevelopment) =>
        exception switch
        {
            ArgumentOutOfRangeException or ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                exception.Message),

            InvalidOperationException ioe when ioe.Message.Contains("not found", StringComparison.OrdinalIgnoreCase) => (
                StatusCodes.Status404NotFound,
                "Not Found",
                ioe.Message),

            InvalidOperationException ioe => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                ioe.Message),

            DbUpdateException => (
                StatusCodes.Status409Conflict,
                "Conflict",
                "The request could not be completed due to a conflict with the current state of the resource."),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Server error",
                isDevelopment ? exception.ToString() : "An unexpected error occurred.")
        };
}
