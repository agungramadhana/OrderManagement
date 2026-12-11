using OrderManagement.Infrastructure.BaseResponses;
using OrderManagement.Infrastructure.Exceptions;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OrderManagement.WebApi.Infrastructures
{
    public class GlobalExceptionHandling
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionHandling(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleAsync(context, ex);
            }
        }

        public sealed class IgnoreResultManipulatorAttribute : Attribute { }

        private static Task HandleAsync(HttpContext context, Exception ex)
        {
            var path   = context.Request.Path.HasValue  ? context.Request.Path.Value  : "";
            var method = context.Request.Method;

            BaseResponse response = ex switch
            {
                ValidationException ve => BaseResponse.Fail(
                    ve.StatusCode, ve.Message, path, method,
                    code: "VALIDATION_ERROR",
                    errors: ve.Errors),

                InsufficientStockException ise => BaseResponse.Fail(
                    ise.StatusCode, ise.Message, path, method,
                    code: ise.ErrorCode),

                AppException ae => BaseResponse.Fail(
                    ae.StatusCode, ae.Message, path, method),

                _ => BaseResponse.Fail(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred.",
                    path,
                    method,
                    innerMessage: ex.InnerException?.Message ?? ex.Message)
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = response.StatusCode;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy         = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition       = JsonIgnoreCondition.WhenWritingNull,
                Converters                   = { new JsonStringEnumConverter() }
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }

    public static class ExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
            => builder.UseMiddleware<GlobalExceptionHandling>();
    }
}
