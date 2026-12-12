using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>422 — business rule violation.</summary>
public class UnprocessableEntityException : AppException
{
    public UnprocessableEntityException(string message = "Entity tidak dapat diproses.")
        : base((int)HttpStatusCode.UnprocessableEntity, message) { }

    public UnprocessableEntityException(string message, Exception inner)
        : base((int)HttpStatusCode.UnprocessableEntity, message, inner) { }
}
