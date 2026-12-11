using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>422 — the entity cannot be processed in its current state (business rule violation).</summary>
    public class UnprocessableEntityException : AppException
    {
        public UnprocessableEntityException(string message = "The entity cannot be processed.")
            : base((int)HttpStatusCode.UnprocessableEntity, message) { }

        public UnprocessableEntityException(string message, Exception inner)
            : base((int)HttpStatusCode.UnprocessableEntity, message, inner) { }
    }
}
