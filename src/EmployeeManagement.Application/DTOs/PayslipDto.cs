namespace EmployeeManagement.Application.DTOs;

public sealed record PayslipDto(
    int EmployeeId,
    string EmployeeName,
    string Department,
    string PayrollMonth,
    decimal BaseSalary,
    IReadOnlyList<PayrollComponentDto> Allowances,
    decimal TotalAllowances,
    decimal GrossSalary,
    decimal TaxableIncome,
    IReadOnlyList<TaxBracketBreakdownDto> TaxBreakdown,
    decimal TotalIncomeTax,
    decimal InsuranceRate,
    decimal InsuranceBasis,
    decimal? InsuranceCap,
    bool InsuranceCapReached,
    decimal SocialInsurance,
    IReadOnlyList<PayrollComponentDto> OtherDeductions,
    decimal TotalOtherDeductions,
    decimal NetSalary);

public sealed record PayrollComponentDto(string Code, string Description, decimal Amount);

public sealed record TaxBracketBreakdownDto(
    string Label,
    decimal FromAmount,
    decimal? ToAmount,
    decimal Rate,
    decimal TaxableAmount,
    decimal TaxAmount);
