using System.Security.Claims;

namespace MVCtemplate.Web.Middlewares
{
    public class UserLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public UserLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string userId = GetUserId(context);
            
            using (Serilog.Context.LogContext.PushProperty("UserId", userId))
            using (Serilog.Context.LogContext.PushProperty("RequestId", context.TraceIdentifier))
            using (Serilog.Context.LogContext.PushProperty("RequestPath", context.Request.Path))
            using (Serilog.Context.LogContext.PushProperty("RequestMethod", context.Request.Method))
            {
                await _next(context);
                Serilog.Log.ForContext("UserId", userId).Information("Handled request {RequestPath} {RequestMethod}", context.Request.Path, context.Request.Method);
            }
        }

        private static string GetUserId(HttpContext context)
        {
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                // Try different claim types for user ID
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? context.User.FindFirst(ClaimTypes.Name)?.Value
                          ?? context.User.FindFirst("sub")?.Value
                          ?? context.User.FindFirst("user_id")?.Value
                          ?? context.User.Identity?.Name;

                return userId ?? "unknown";
            }

            return "anonymous";
        }
    }
}
