namespace OrderManagement.Application.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(int statusCode, string message) : base(message)
        => StatusCode = statusCode;

    protected AppException(int statusCode, string message, Exception inner)
        : base(message, inner) => StatusCode = statusCode;
}
