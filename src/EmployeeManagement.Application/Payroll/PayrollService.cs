using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.Payroll;

public sealed class PayrollService : IPayrollService
{
    private readonly IEmployeeRepository _repository;
    private readonly IPayrollConfigurationProvider _configurationProvider;

    public PayrollService(
        IEmployeeRepository repository,
        IPayrollConfigurationProvider configurationProvider)
    {
        _repository = repository;
        _configurationProvider = configurationProvider;
    }

    public async Task<PayslipDto> GeneratePayslipAsync(
        int employeeId,
        string? month,
        CancellationToken cancellationToken = default)
    {
        var payrollMonth = PayrollMonth.Parse(month);

        var employee = await _repository.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
        {
            throw new EmployeeNotFoundException(employeeId);
        }

        if (!employee.IsActive)
        {
            throw new InactiveEmployeeException(employeeId);
        }

        var configuration = _configurationProvider.GetConfiguration();

        return PayrollCalculator.Calculate(employee, payrollMonth, configuration);
    }
}
