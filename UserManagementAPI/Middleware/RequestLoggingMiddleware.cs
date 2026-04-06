using System.Diagnostics;

namespace UserManagementAPI.Middleware;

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
        var requestId = Guid.NewGuid().ToString("N")[..8];
        var method = context.Request.Method;
        var path = context.Request.Path;
        var query = context.Request.QueryString;

        _logger.LogInformation("[{RequestId}] Incoming {Method} {Path}{Query}",
            requestId, method, path, query);

        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        _logger.LogInformation("[{RequestId}] Response {StatusCode} returned in {Elapsed}ms",
            requestId, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
    }
}
