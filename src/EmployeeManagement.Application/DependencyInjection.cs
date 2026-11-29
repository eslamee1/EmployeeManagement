using EmployeeManagement.Application.Admin;
using EmployeeManagement.Application.Auth;
using EmployeeManagement.Application.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Payroll;
using EmployeeManagement.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<EmployeeValidator>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IPayrollService, PayrollService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
