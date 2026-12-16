using System.Diagnostics;

namespace ParcelTrack.Middleware;

public class RequestLogMiddleware
{
    private readonly RequestDelegate _next;
    public RequestLogMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var id = Guid.NewGuid().ToString("N")[..8];
        var timer = Stopwatch.StartNew();
        context.Response.Headers["X-Request-Id"] = id;
        try
        {
            await _next(context);
        }
        finally
        {
            timer.Stop();
            Console.WriteLine($"[{id}] {context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} in {timer.ElapsedMilliseconds} ms");
        }
    }
}
