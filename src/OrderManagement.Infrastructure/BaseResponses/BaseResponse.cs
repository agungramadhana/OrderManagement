namespace OrderManagement.Infrastructure.BaseResponses
{
    /// <summary>
    /// Envelope returned by every endpoint, success and failure alike.
    /// </summary>
    public sealed class BaseResponse
    {
        /// <summary>true when StatusCode is in the 2xx range.</summary>
        public bool IsSuccess { get; init; }

        /// <summary>HTTP status code mirrored in the body for client convenience.</summary>
        public int StatusCode { get; init; }

        /// <summary>Human-readable summary.</summary>
        public string Message { get; init; } = string.Empty;

        /// <summary>Machine-readable error code, e.g. INSUFFICIENT_STOCK.</summary>
        public string? Code { get; init; }

        /// <summary>Inner exception message — only populated on 500.</summary>
        public string? InnerMessage { get; init; }

        /// <summary>Request path, e.g. /api/v1/orders.</summary>
        public string? Path { get; init; }

        /// <summary>HTTP verb, e.g. GET.</summary>
        public string? Method { get; init; }

        /// <summary>Response payload on success; null on failure.</summary>
        public object? Data { get; init; }

        /// <summary>
        /// Field-level validation errors, keyed by property name.
        /// Only present on 400/422 responses that carry validation details.
        /// </summary>
        public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

        // ── Factories ────────────────────────────────────────────────────────

        public static BaseResponse Ok(object? data, string path, string method) =>
            new()
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Ok",
                Path = path,
                Method = method,
                Data = data
            };

        public static BaseResponse Fail(
            int statusCode,
            string message,
            string path,
            string method,
            string? code = null,
            string? innerMessage = null,
            IReadOnlyDictionary<string, string[]>? errors = null) =>
            new()
            {
                IsSuccess    = false,
                StatusCode   = statusCode,
                Message      = message,
                Code         = code,
                Path         = path,
                Method       = method,
                InnerMessage = innerMessage,
                Errors       = errors
            };
    }
}
