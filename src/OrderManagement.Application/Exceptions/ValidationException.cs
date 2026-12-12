using System.Net;

namespace OrderManagement.Application.Exceptions;

/// <summary>422 — validasi field gagal, membawa daftar error per field.</summary>
public class ValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors,
        string message = "Satu atau lebih validasi gagal.")
        : base((int)HttpStatusCode.UnprocessableEntity, message)
    {
        Errors = errors;
    }

    public ValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = [error] }) { }
}
