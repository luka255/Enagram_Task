using System.Text.Json;
using MoneyTransfer.Domain.Exceptions;

namespace MoneyTransfer.WebAPI.Middleware;

/// <summary>
/// Catches all unhandled exceptions and converts them to structured JSON error responses.
/// Maps domain exceptions to appropriate HTTP status codes.
/// </summary>
public class GlobalExceptionHandlerMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlerMiddleware> logger)
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            InsufficientFundsException e => (StatusCodes.Status422UnprocessableEntity, e.Message),
            NotFoundException e          => (StatusCodes.Status404NotFound, e.Message),
            DomainException e            => (StatusCodes.Status400BadRequest, e.Message),
            _                            => (StatusCodes.Status500InternalServerError,
                                             "An unexpected error occurred. Please try again later.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = statusCode;

        var body = new
        {
            status  = statusCode,
            error   = message,
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(body, _jsonOptions));
    }
}
