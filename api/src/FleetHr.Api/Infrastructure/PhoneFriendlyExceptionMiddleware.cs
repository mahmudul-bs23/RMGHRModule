using System.Diagnostics;

namespace FleetHr.Api.Infrastructure;

public sealed record ApiErrorDetail(string Field, string Message);

public sealed record ApiErrorResponse(
    string Code,
    string Message,
    IReadOnlyList<ApiErrorDetail> Details,
    string TraceId);

public sealed partial class PhoneFriendlyExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PhoneFriendlyExceptionMiddleware> _logger;

    public PhoneFriendlyExceptionMiddleware(RequestDelegate next, ILogger<PhoneFriendlyExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            LogUnhandledException(_logger, ex, traceId);
            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            var payload = new ApiErrorResponse(
                "INTERNAL_ERROR",
                "Something went wrong while processing your request. Please try again.",
                [],
                traceId);
            await context.Response.WriteAsJsonAsync(payload);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception for TraceId {TraceId}")]
    private static partial void LogUnhandledException(ILogger logger, Exception ex, string traceId);
}
