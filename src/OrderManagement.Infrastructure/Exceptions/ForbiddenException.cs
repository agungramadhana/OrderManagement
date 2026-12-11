using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>403 — the caller is authenticated but not permitted to perform this action.</summary>
    public class ForbiddenException : AppException
    {
        public ForbiddenException(string message = "You do not have permission to perform this action.")
            : base((int)HttpStatusCode.Forbidden, message) { }

        public ForbiddenException(string message, Exception inner)
            : base((int)HttpStatusCode.Forbidden, message, inner) { }
    }
}
