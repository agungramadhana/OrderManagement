using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>409 — the request conflicts with the current state of the resource (e.g. duplicate key).</summary>
    public class ConflictException : AppException
    {
        public ConflictException(string message = "A conflict occurred.")
            : base((int)HttpStatusCode.Conflict, message) { }

        public ConflictException(string message, Exception inner)
            : base((int)HttpStatusCode.Conflict, message, inner) { }
    }
}
