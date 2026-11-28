using EmployeeManagement.Application.Configuration;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Infrastructure.Configuration;

public sealed class PayrollConfigurationProvider : IPayrollConfigurationProvider
{
    private readonly PayrollOptions _options;

    public PayrollConfigurationProvider(PayrollOptions options)
    {
        _options = options;
    }

    public PayrollConfiguration GetConfiguration() => _options.ToDomainConfiguration();
}
