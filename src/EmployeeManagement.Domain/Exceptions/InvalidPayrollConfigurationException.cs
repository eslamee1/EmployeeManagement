namespace EmployeeManagement.Domain.Exceptions;

public sealed class InvalidPayrollConfigurationException : DomainException
{
    public InvalidPayrollConfigurationException(string message) : base(message)
    {
    }
}
