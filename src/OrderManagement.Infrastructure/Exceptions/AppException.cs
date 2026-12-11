namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>
    /// Base class for all application exceptions. Carries an HTTP status code
    /// so the middleware can map it without an exhaustive switch on concrete types.
    /// </summary>
    public abstract class AppException : Exception
    {
        public int StatusCode { get; }

        protected AppException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        protected AppException(int statusCode, string message, Exception inner)
            : base(message, inner)
        {
            StatusCode = statusCode;
        }
    }
}
