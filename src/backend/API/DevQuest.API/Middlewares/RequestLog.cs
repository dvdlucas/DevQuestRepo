using System.Diagnostics;

namespace DevQuest.API.Middlewares;

public sealed class RequestLog(RequestDelegate next, ILogger<RequestLog> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "unmatched";
        await next(context);
        if (!context.Request.Path.StartsWithSegments("/api")) return;

        var status = context.Response.StatusCode;
        var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Information;
        logger.Log(level,
            "HTTP {Method} {Route} returned {Status} in {ElapsedMs:0.0} ms ({TraceId})",
            context.Request.Method, route, status, Stopwatch.GetElapsedTime(started).TotalMilliseconds,
            context.TraceIdentifier);
    }
}
