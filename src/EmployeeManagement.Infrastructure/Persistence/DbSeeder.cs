using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Persistence;

/// <summary>
/// Idempotent development seed data. Departments are a field on the employee, so seeding
/// employees also seeds the department filter list.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        if (await context.Employees.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;

        var employees = new[]
        {
            new Employee("Nadia Hassan", "nadia.hassan@example.com", "Engineering Manager", "Engineering", new DateOnly(2019, 3, 4), 42000m, EmployeeStatus.Active, now),
            new Employee("Omar Khaled", "omar.khaled@example.com", "Senior Backend Engineer", "Engineering", new DateOnly(2020, 7, 15), 31000m, EmployeeStatus.Active, now),
            new Employee("Sara Mostafa", "sara.mostafa@example.com", "Frontend Engineer", "Engineering", new DateOnly(2022, 1, 10), 24500m, EmployeeStatus.Active, now),
            new Employee("Youssef Adel", "youssef.adel@example.com", "QA Engineer", "Engineering", new DateOnly(2023, 5, 22), 18000m, EmployeeStatus.Inactive, now),
            new Employee("Mariam Fouad", "mariam.fouad@example.com", "HR Business Partner", "Human Resources", new DateOnly(2018, 11, 1), 21000m, EmployeeStatus.Active, now),
            new Employee("Khaled Sami", "khaled.sami@example.com", "Recruiter", "Human Resources", new DateOnly(2024, 2, 19), 14500m, EmployeeStatus.Active, now),
            new Employee("Laila Nabil", "laila.nabil@example.com", "Financial Controller", "Finance", new DateOnly(2017, 9, 12), 38000m, EmployeeStatus.Active, now),
            new Employee("Ahmed Tarek", "ahmed.tarek@example.com", "Payroll Specialist", "Finance", new DateOnly(2021, 4, 6), 19500m, EmployeeStatus.Active, now),
            new Employee("Hana Ibrahim", "hana.ibrahim@example.com", "Accountant", "Finance", new DateOnly(2022, 8, 30), 16000m, EmployeeStatus.Active, now),
            new Employee("Ziad Mahmoud", "ziad.mahmoud@example.com", "Sales Lead", "Sales", new DateOnly(2019, 12, 2), 27000m, EmployeeStatus.Active, now),
            new Employee("Rana Fathy", "rana.fathy@example.com", "Account Executive", "Sales", new DateOnly(2023, 3, 13), 17000m, EmployeeStatus.Active, now),
            new Employee("Tamer Youssef", "tamer.youssef@example.com", "Operations Manager", "Operations", new DateOnly(2016, 6, 20), 33000m, EmployeeStatus.Active, now),
            new Employee("Dina Ashraf", "dina.ashraf@example.com", "Operations Coordinator", "Operations", new DateOnly(2024, 1, 8), 13500m, EmployeeStatus.Inactive, now),
            new Employee("Sherif Amin", "sherif.amin@example.com", "Marketing Manager", "Marketing", new DateOnly(2020, 10, 5), 26000m, EmployeeStatus.Active, now)
        };

        await context.Employees.AddRangeAsync(employees, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded {Count} sample employees.", employees.Length);
    }
}
