namespace EmployeeManagement.Domain.Payroll;

/// <summary>
/// A named fixed monthly amount. The same shape is used for allowances (added to gross)
/// and other deductions (subtracted from net), so new types can be added purely via configuration.
/// </summary>
public sealed record PayrollComponent(string Code, string Description, decimal Amount);
