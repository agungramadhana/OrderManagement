using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>400 — input tidak valid atau request malformed.</summary>
public class BadRequestException : AppException
{
    public BadRequestException(string message = "Bad request.")
        : base((int)HttpStatusCode.BadRequest, message) { }

    public BadRequestException(string message, Exception inner)
        : base((int)HttpStatusCode.BadRequest, message, inner) { }
}
