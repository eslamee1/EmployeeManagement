namespace EmployeeManagement.Domain.Exceptions;

public sealed class InactiveEmployeeException : DomainException
{
    public int EmployeeId { get; }

    public InactiveEmployeeException(int employeeId)
        : base($"Employee '{employeeId}' is inactive, so a payslip cannot be generated. Activate the employee first.")
    {
        EmployeeId = employeeId;
    }
}
