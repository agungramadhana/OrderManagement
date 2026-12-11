using System.Net;

namespace OrderManagement.Infrastructure.Exceptions
{
    /// <summary>
    /// 422 — the request is well-formed but contains semantic validation errors.
    /// <para><c>Errors</c> maps each field name to one or more error messages.</para>
    /// </summary>
    public class ValidationException : AppException
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public ValidationException(IReadOnlyDictionary<string, string[]> errors, string message = "One or more validation errors occurred.")
            : base((int)HttpStatusCode.UnprocessableEntity, message)
        {
            Errors = errors;
        }

        /// <summary>Convenience constructor for a single-field error.</summary>
        public ValidationException(string field, string error)
            : this(new Dictionary<string, string[]> { [field] = new[] { error } }) { }
    }
}
