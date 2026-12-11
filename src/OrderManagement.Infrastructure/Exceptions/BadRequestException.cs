using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>400 — the request is malformed or contains invalid input.</summary>
    public class BadRequestException : AppException
    {
        public BadRequestException(string message = "Bad request.")
            : base((int)HttpStatusCode.BadRequest, message) { }

        public BadRequestException(string message, Exception inner)
            : base((int)HttpStatusCode.BadRequest, message, inner) { }
    }
}
