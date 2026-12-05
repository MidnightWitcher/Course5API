namespace UserManagementAPI.Middleware;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(
        RequestDelegate next,
        ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        _logger.LogInformation(
                "{Timestamp} | {Method} | {Path} | {StatusCode}",
                DateTime.UtcNow,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode);
    }
}