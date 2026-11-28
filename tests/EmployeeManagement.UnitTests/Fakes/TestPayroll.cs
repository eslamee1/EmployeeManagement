using EmployeeManagement.Application.Configuration;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.UnitTests.Fakes;

internal sealed class FixedPayrollConfigurationProvider : IPayrollConfigurationProvider
{
    private readonly PayrollConfiguration _configuration;

    public FixedPayrollConfigurationProvider(PayrollConfiguration configuration)
    {
        _configuration = configuration;
    }

    public PayrollConfiguration GetConfiguration() => _configuration;
}

internal static class TestPayroll
{
    public const decimal TransportAllowance = 1200m;
    public const decimal HousingAllowance = 2500m;
    public const decimal LoanDeduction = 500m;

    /// <summary>
    /// Mirrors the sample configuration in appsettings.json:
    /// 0% up to 10,000; 10% from 10,000 to 20,000; 20% above 20,000.
    /// </summary>
    public static PayrollConfiguration Standard(
        decimal insuranceRate = 0.11m,
        decimal? insuranceCap = 2500m,
        IReadOnlyList<PayrollComponent>? allowances = null,
        IReadOnlyList<PayrollComponent>? otherDeductions = null,
        IReadOnlyList<TaxBracket>? brackets = null)
        => new(
            brackets ?? DefaultBrackets(),
            insuranceRate,
            insuranceCap,
            allowances ?? DefaultAllowances(),
            otherDeductions ?? DefaultDeductions());

    public static IReadOnlyList<TaxBracket> DefaultBrackets() => new[]
    {
        new TaxBracket(0m, 10_000m, 0m, "0 - 10,000 (0%)"),
        new TaxBracket(10_000m, 20_000m, 0.10m, "10,000 - 20,000 (10%)"),
        new TaxBracket(20_000m, null, 0.20m, "Above 20,000 (20%)")
    };

    public static IReadOnlyList<PayrollComponent> DefaultAllowances() => new[]
    {
        new PayrollComponent("TRANSPORT", "Transport allowance", TransportAllowance),
        new PayrollComponent("HOUSING", "Housing allowance", HousingAllowance)
    };

    public static IReadOnlyList<PayrollComponent> DefaultDeductions() => new[]
    {
        new PayrollComponent("LOAN", "Monthly loan repayment", LoanDeduction)
    };
}
