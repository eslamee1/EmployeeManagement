using EmployeeManagement.Application.Auth;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        await SeedEmployeesAsync(context, logger, cancellationToken);
        await SeedRbacAsync(context, logger, cancellationToken);
    }

    private static async Task SeedEmployeesAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken)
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

    private static async Task SeedRbacAsync(AppDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        if (!await context.Roles.AnyAsync(cancellationToken))
        {
            var permissions = new[]
            {
                new Permission("employees.read", "Read employees", "View employee list and details", "Employees", now),
                new Permission("employees.write", "Manage employees", "Create, update and delete employees", "Employees", now),
                new Permission("payroll.read", "Read payroll", "View payslips", "Payroll", now),
                new Permission("users.read", "Read users", "View users and roles", "Admin", now),
                new Permission("users.write", "Manage users", "Create and update users and role assignments", "Admin", now),
                new Permission("roles.read", "Read roles", "View roles and permissions", "Admin", now),
                new Permission("activity.read", "Read activity logs", "View user activity logs", "Admin", now)
            };
            await context.Permissions.AddRangeAsync(permissions, cancellationToken);

            var hrRole = new Role("HR", "Human resources administrator", true, now);
            var employeeRole = new Role("Employee", "Regular employee", true, now);
            await context.Roles.AddRangeAsync(new[] { hrRole, employeeRole });

            var adminModule = new Module("admin", "Administration", "User and access management");
            var hrModule = new Module("hr", "HR", "Employee and payroll management");
            await context.Modules.AddRangeAsync(new[] { adminModule, hrModule });
            await context.SaveChangesAsync(cancellationToken);

            var pages = new[]
            {
                new Page(adminModule.Id, "admin.users", "User Management", "/admin/users"),
                new Page(adminModule.Id, "admin.roles", "Roles & Permissions", "/admin/roles"),
                new Page(adminModule.Id, "admin.activity", "Activity Log", "/admin/activity"),
                new Page(hrModule.Id, "hr.employees", "Employees", "/employees"),
                new Page(hrModule.Id, "hr.payroll", "Payroll", "/payroll")
            };
            await context.Pages.AddRangeAsync(pages, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            foreach (var permission in permissions)
                context.RolePermissions.Add(new RolePermission(hrRole.Id, permission.Id));
            var payrollRead = permissions.First(p => p.Code == "payroll.read");
            context.RolePermissions.Add(new RolePermission(employeeRole.Id, payrollRead.Id));
            await context.SaveChangesAsync(cancellationToken);
        }

        if (await context.AppUsers.AnyAsync(cancellationToken))
        {
            return;
        }

        var hr = await context.Roles.FirstAsync(r => r.Name == "HR", cancellationToken);
        var empRole = await context.Roles.FirstAsync(r => r.Name == "Employee", cancellationToken);
        var employee = await context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Email == "ahmed.tarek@example.com", cancellationToken);

        if (employee is null)
        {
            logger.LogWarning("Skipping auth user seed because the demo employee was not found.");
            return;
        }

        var (hrHash, hrSalt) = PasswordHasher.Hash("Demo.HR.2026!");
        var (empHash, empSalt) = PasswordHasher.Hash("Demo.Employee.2026!");
        var hrUser = new AppUser("hr", "HR Administrator", hrHash, hrSalt, true, null, now);
        var empUser = new AppUser("emp", "Ahmed Tarek", empHash, empSalt, true, employee.Id, now);
        await context.AppUsers.AddRangeAsync(new[] { hrUser, empUser });
        await context.SaveChangesAsync(cancellationToken);

        context.UserRoles.Add(new UserRole(hrUser.Id, hr.Id));
        context.UserRoles.Add(new UserRole(empUser.Id, empRole.Id));
        context.UserActivityLogs.Add(new UserActivityLog(hrUser.Id, hrUser.Username, "seed", "System", "rbac", "Seeded default demo users.", now));
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded demo auth users.");
    }
}
