using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>409 — konflik dengan state resource saat ini.</summary>
public class ConflictException : AppException
{
    public ConflictException(string message = "Terjadi konflik.")
        : base((int)HttpStatusCode.Conflict, message) { }

    public ConflictException(string message, Exception inner)
        : base((int)HttpStatusCode.Conflict, message, inner) { }
}
