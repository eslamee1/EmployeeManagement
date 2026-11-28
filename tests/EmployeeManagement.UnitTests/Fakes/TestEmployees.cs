using System.Reflection;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.UnitTests.Fakes;

internal static class TestEmployees
{
    private static readonly PropertyInfo IdProperty =
        typeof(Employee).GetProperty(nameof(Employee.Id))!;

    public static Employee Create(
        decimal baseSalary = 20_000m,
        EmployeeStatus status = EmployeeStatus.Active,
        int id = 1,
        string fullName = "Jane Doe",
        string email = "jane.doe@example.com",
        string jobTitle = "Engineer",
        string department = "Engineering",
        DateOnly? hireDate = null)
    {
        var employee = new Employee(
            fullName,
            email,
            jobTitle,
            department,
            hireDate ?? new DateOnly(2021, 5, 10),
            baseSalary,
            status,
            FixedClock.DefaultUtcNow);

        IdProperty.SetValue(employee, id);
        return employee;
    }
}
