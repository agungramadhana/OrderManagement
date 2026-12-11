using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrderManagement.Infrastructure.BaseResponses;
using System.Text.Json;
using System.Text.Json.Serialization;
using static OrderManagement.WebApi.Infrastructures.GlobalExceptionHandling;

namespace OrderManagement.WebApi.Infrastructures
{
    public class BaseResponseHandling : IResultFilter
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy         = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition       = JsonIgnoreCondition.WhenWritingNull,
            Converters                   = { new JsonStringEnumConverter() }
        };

        public void OnResultExecuted(ResultExecutedContext context) { }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is not ObjectResult result)
                return;

            var payload        = result.Value;
            var actionMetadata = context.ActionDescriptor.EndpointMetadata;

            // Endpoints decorated with [IgnoreResultManipulator] bypass the envelope.
            if (actionMetadata.Any(m => m is IgnoreResultManipulatorAttribute))
            {
                context.Result = new JsonResult(payload, _options);
                return;
            }

            var path   = context.HttpContext.Request.Path.HasValue ? context.HttpContext.Request.Path.Value : "";
            var method = context.HttpContext.Request.Method;

            // MediatR Unit (void commands) → no payload.
            var envelope = BaseResponse.Ok(
                payload is Unit ? null : payload,
                path,
                method);

            context.Result = new JsonResult(envelope, _options);
        }
    }
}
