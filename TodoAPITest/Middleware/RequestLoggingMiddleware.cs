using System.Diagnostics;

namespace TodoAPITest.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // 1. Log the incoming request to the console/terminal
        _logger.LogInformation("HTTP Request Information: Method {Method}, Path {Path}",
            context.Request.Method, context.Request.Path);

        // 2. Add a hook to catch the response right before it is sent to Swagger
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            var responseTime = stopwatch.ElapsedMilliseconds;

            // This adds the "X-Response-Time-ms" header which you will see in Swagger
            context.Response.Headers.Append("X-Response-Time-ms", responseTime.ToString());

            // Also log the outgoing response to the console/terminal
            _logger.LogInformation("HTTP Response Information: Status Code {StatusCode}, Duration {Elapsed}ms",
                context.Response.StatusCode, responseTime);

            return Task.CompletedTask;
        });

        await _next(context); // Call the next piece of middleware
    }
}