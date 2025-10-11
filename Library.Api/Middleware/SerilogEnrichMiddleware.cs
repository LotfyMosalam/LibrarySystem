using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System.Threading.Tasks;
using System.Security.Claims;

namespace Library.Api.Middleware
{
    public class SerilogEnrichMiddleware
    {
        private readonly RequestDelegate _next;
        public SerilogEnrichMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = context.User?.FindFirst(ClaimTypes.Email)?.Value;
            var path = context.Request?.Path.ToString();

            using (LogContext.PushProperty("UserId", userId ?? "anonymous"))
            using (LogContext.PushProperty("UserEmail", email ?? "anonymous"))
            using (LogContext.PushProperty("RequestPath", path))
            {
                await _next(context);
            }
        }
    }

    public static class SerilogEnrichMiddlewareExtensions
    {
        public static IApplicationBuilder UseSerilogEnrich(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SerilogEnrichMiddleware>();
        }
    }
}
