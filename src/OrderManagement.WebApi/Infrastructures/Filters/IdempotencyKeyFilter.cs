using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrderManagement.Infrastructure.BaseResponses;
using OrderManagement.Infrastructure.Exceptions;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OrderManagement.WebApi.Infrastructures.Filters
{
    public sealed class IdempotencyKeyFilter : IActionFilter
    {
        private const int MaxKeyLength = 128;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy   = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters             = { new JsonStringEnumConverter() }
        };

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http   = context.HttpContext;
            var path   = http.Request.Path.HasValue ? http.Request.Path.Value! : string.Empty;
            var method = http.Request.Method;

            if (!http.Request.Headers.TryGetValue("Idempotency-Key", out var keyValues)
                || string.IsNullOrWhiteSpace(keyValues))
            {
                context.Result = FailResult(
                    (int)HttpStatusCode.BadRequest,
                    "Header 'Idempotency-Key' wajib disertakan.",
                    path, method);
                return;
            }

            var key = keyValues.ToString().Trim();

            if (key.Length > MaxKeyLength)
            {
                context.Result = FailResult(
                    (int)HttpStatusCode.BadRequest,
                    $"Idempotency-Key terlalu panjang (maksimum {MaxKeyLength} karakter).",
                    path, method);
                return;
            }

            var endpoint = http.GetEndpoint() is RouteEndpoint re
                ? "/" + re.RoutePattern.RawText
                : path;

            http.Items["IdempotencyKey"]      = key;
            http.Items["Endpoint"]    = endpoint;
        }

        public void OnActionExecuted(ActionExecutedContext context) { }

        private static JsonResult FailResult(int statusCode, string message, string path, string method)
        {
            var body = BaseResponse.Fail(statusCode, message, path, method);
            return new JsonResult(body, _jsonOptions) { StatusCode = statusCode };
        }
    }
}
