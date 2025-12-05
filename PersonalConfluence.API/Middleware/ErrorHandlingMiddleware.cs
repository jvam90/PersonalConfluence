using PersonalConfluence.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace PersonalConfluence.API.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }catch (Exception exception)
            {
                await HandleException(context, exception);
            }
        }

        private Task HandleException(HttpContext context, Exception exception)
        {
            HttpStatusCode code = HttpStatusCode.InternalServerError;

            context.Response.ContentType = "application/json";

            var result = string.Empty;

            switch (exception)
            {
                case NotFoundException:
                    code = HttpStatusCode.NotFound;
                    break;
                case CustomValidationException customValidationException:
                    code = HttpStatusCode.BadRequest;
                    result = JsonSerializer.Serialize(customValidationException.ErrosValidacao);
                    break;
            }

            context.Response.StatusCode = (int)code;

            return context.Response.WriteAsync(result);
        }

    }
}
