using EmployeeManagement.Application.Configuration;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Infrastructure.Configuration;

/// <summary>
/// Adapts the bound <see cref="PayrollOptions"/> to the domain's <see cref="PayrollConfiguration"/>.
/// Registered as a singleton: payroll parameters are deployment configuration and only change
/// with a restart (documented in the README).
/// </summary>
public sealed class PayrollConfigurationProvider : IPayrollConfigurationProvider
{
    private readonly PayrollOptions _options;

    public PayrollConfigurationProvider(PayrollOptions options)
    {
        _options = options;
    }

    public PayrollConfiguration GetConfiguration() => _options.ToDomainConfiguration();
}
