using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;

    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Capture request path
        var requestPath = context.Request.Path;

        // Continue pipeline
        await _next(context);

        // Capture response status code
        var statusCode = context.Response.StatusCode;

        // Log for auditing
        Console.WriteLine($"[AUDIT] Request Path: {requestPath}, Response Status Code: {statusCode}");
    }
}
