using System.Net;
using System.Text.Json;

namespace FieldMapExplorer.Api.Middleware;

/// <summary>
/// Catches unhandled exceptions and returns a consistent JSON error envelope.
/// Keeps controller actions free of repetitive try/catch boilerplate.
/// </summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteErrorResponseAsync(context, ex);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var payload = new { error = "An unexpected error occurred.", detail = ex.Message };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
