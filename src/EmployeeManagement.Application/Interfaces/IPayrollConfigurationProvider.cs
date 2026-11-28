using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Application.Interfaces;

public interface IPayrollConfigurationProvider
{
    PayrollConfiguration GetConfiguration();
}
