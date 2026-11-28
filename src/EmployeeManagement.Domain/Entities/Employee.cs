using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities;

/// <summary>
/// Core aggregate representing an employee.
/// Pure domain object: no EF Core, ASP.NET Core or React dependencies.
/// </summary>
public sealed class Employee
{
    public int Id { get; private set; }

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string JobTitle { get; private set; } = string.Empty;

    public string Department { get; private set; } = string.Empty;

    public DateOnly HireDate { get; private set; }

    public decimal BaseMonthlySalary { get; private set; }

    public EmployeeStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public bool IsActive => Status == EmployeeStatus.Active;

    // Required by EF Core materialisation.
    private Employee()
    {
    }

    public Employee(
        string fullName,
        string email,
        string jobTitle,
        string department,
        DateOnly hireDate,
        decimal baseMonthlySalary,
        EmployeeStatus status,
        DateTime utcNow)
    {
        FullName = fullName;
        Email = email;
        JobTitle = jobTitle;
        Department = department;
        HireDate = hireDate;
        BaseMonthlySalary = baseMonthlySalary;
        Status = status;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public void Update(
        string fullName,
        string email,
        string jobTitle,
        string department,
        DateOnly hireDate,
        decimal baseMonthlySalary,
        EmployeeStatus status,
        DateTime utcNow)
    {
        FullName = fullName;
        Email = email;
        JobTitle = jobTitle;
        Department = department;
        HireDate = hireDate;
        BaseMonthlySalary = baseMonthlySalary;
        Status = status;
        UpdatedAtUtc = utcNow;
    }
}
