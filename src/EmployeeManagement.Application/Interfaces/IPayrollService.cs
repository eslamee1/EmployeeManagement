using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Interfaces;

public interface IPayrollService
{
    Task<PayslipDto> GeneratePayslipAsync(int employeeId, string? month, CancellationToken cancellationToken = default);
}
