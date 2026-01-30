using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace UserManagementAPI.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var method = context.Request.Method;
            var path = context.Request.Path + context.Request.QueryString;

            _logger.LogInformation("Incoming request: {Method} {Path}", method, path);

            var sw = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log exception and rethrow so that the global exception handler/middleware can handle it
                _logger.LogError(ex, "Unhandled exception while processing request {Method} {Path}", method, path);
                throw;
            }
            finally
            {
                sw.Stop();
                var statusCode = context.Response?.StatusCode;
                _logger.LogInformation("Outgoing response: {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds}ms", method, path, statusCode, sw.ElapsedMilliseconds);
            }
        }
    }

    public static class RequestResponseLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
        }
    }
}