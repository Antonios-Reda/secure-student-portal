using Microsoft.EntityFrameworkCore;

namespace SecureStudentPortal.Api.Middleware;

/// <summary>
/// The single place where an unexpected exception is turned into a safe HTTP answer.
///
/// What the user gets:   a short, general message + a reference code
/// What the log gets:    the full exception (stack trace, SQL error, inner exception)
///
/// The reference code is the bridge: the user can quote "REF 7F3A1C9B" to the
/// administrator, and the administrator finds the details in logs\app-*.log
/// without the details ever being sent to the browser.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (DbUpdateException exception)
        {
            var reference = NewReference();
            _logger.LogError(exception, "Database update failed. Reference {Reference}. Path {Path}.",
                reference, context.Request.Path);
            await WriteAsync(context, StatusCodes.Status409Conflict,
                "The data could not be saved. Please check the values and try again.", reference);
        }
        catch (Exception exception)
        {
            var reference = NewReference();
            _logger.LogError(exception, "Unhandled exception. Reference {Reference}. Path {Path}. Method {Method}.",
                reference, context.Request.Path, context.Request.Method);
            await WriteAsync(context, StatusCodes.Status500InternalServerError,
                "Something went wrong on our side. Please try again later.", reference);
        }
    }

    private static string NewReference() =>
        Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    private static async Task WriteAsync(HttpContext context, int statusCode, string message, string reference)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message, reference });
    }
}
