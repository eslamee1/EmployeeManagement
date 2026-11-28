using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Application.Interfaces;

/// <summary>
/// Supplies the payroll parameters. Implemented in Infrastructure from application configuration.
/// </summary>
public interface IPayrollConfigurationProvider
{
    PayrollConfiguration GetConfiguration();
}
