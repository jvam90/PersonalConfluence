using PersonalConfluence.API.Middleware;

namespace PersonalConfluence.API
{
    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomHandlers(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
