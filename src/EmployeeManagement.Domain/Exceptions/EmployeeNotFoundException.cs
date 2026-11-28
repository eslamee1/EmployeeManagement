namespace EmployeeManagement.Domain.Exceptions;

public sealed class EmployeeNotFoundException : DomainException
{
    public int EmployeeId { get; }

    public EmployeeNotFoundException(int employeeId)
        : base($"Employee with id '{employeeId}' was not found.")
    {
        EmployeeId = employeeId;
    }
}
