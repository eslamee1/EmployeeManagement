namespace EmployeeManagement.Domain.Enums;

/// <summary>
/// Strongly typed representation of an employee's lifecycle status.
/// Persisted as a string so the database remains readable and stable if the enum is reordered.
/// </summary>
public enum EmployeeStatus
{
    Active = 1,
    Inactive = 2
}
