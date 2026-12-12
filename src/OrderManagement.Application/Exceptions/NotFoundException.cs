using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>404 — resource tidak ditemukan.</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message = "Resource tidak ditemukan.")
        : base((int)HttpStatusCode.NotFound, message) { }

    public NotFoundException(string message, Exception inner)
        : base((int)HttpStatusCode.NotFound, message, inner) { }
}
