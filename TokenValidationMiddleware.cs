using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;

    public TokenValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check for Authorization header
        if (!context.Request.Headers.TryGetValue("Authorization", out var token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Token is missing." });
            return;
        }

        // Validate token (for demo: simple static check, replace with JWT validation in production)
        if (!IsValidToken(token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Invalid token." });
            return;
        }

        // Continue pipeline if valid
        await _next(context);
    }

    private bool IsValidToken(string? token)
    {
        // Example: check against a static token
        // In production, validate JWT signature, expiry, claims, etc.
        return token == "Bearer my-secret-token";
    }
}
