using System.Text.Json;

namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    private const string ValidToken =
        "TechHiveSecretToken";

    public AuthenticationMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(
                "Authorization",
                out var authorizationHeader))
        {
            await ReturnUnauthorized(context);
            return;
        }

        var token =
            authorizationHeader.ToString()
            .Replace("Bearer ", "");

        if (token != ValidToken)
        {
            await ReturnUnauthorized(context);
            return;
        }

        await _next(context);
    }

    private static async Task ReturnUnauthorized(
        HttpContext context)
    {
        context.Response.StatusCode =
            StatusCodes.Status401Unauthorized;

        context.Response.ContentType =
            "application/json";

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(
                new
                {
                    error = "Unauthorized."
                }));
    }
}