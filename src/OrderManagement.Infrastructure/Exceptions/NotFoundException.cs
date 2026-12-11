using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>404 — the requested resource does not exist.</summary>
    public class NotFoundException : AppException
    {
        public NotFoundException(string message = "Resource not found.")
            : base((int)HttpStatusCode.NotFound, message) { }

        public NotFoundException(string message, Exception inner)
            : base((int)HttpStatusCode.NotFound, message, inner) { }
    }
}
