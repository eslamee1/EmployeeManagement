namespace EmployeeManagement.Domain.Exceptions;

/// <summary>
/// Base class for all expected business failures. The API maps these to specific HTTP status codes
/// without leaking infrastructure details.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
