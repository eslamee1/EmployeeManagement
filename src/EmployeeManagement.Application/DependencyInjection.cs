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

        return services;
    }
}
