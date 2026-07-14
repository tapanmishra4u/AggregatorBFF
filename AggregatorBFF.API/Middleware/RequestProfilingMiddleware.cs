using System.Diagnostics;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AggregatorBFF.API.Middleware;

public class RequestProfilingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestProfilingMiddleware> _logger;

    public RequestProfilingMiddleware(RequestDelegate next, ILogger<RequestProfilingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        _logger.LogInformation(
            "Request {Method} {Path} took {ElapsedMilliseconds} ms",
            context.Request.Method,
            context.Request.Path,
            stopwatch.ElapsedMilliseconds);
    }
}
