using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Payroll;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Payroll;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.UnitTests.Fakes;
using Xunit;

namespace EmployeeManagement.UnitTests.Payroll;

public sealed class PayrollCalculatorTests
{
    private static readonly PayrollMonth March2026 = PayrollMonth.Parse("2026-03");

    [Fact]
    public void Gross_salary_includes_all_allowances()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), TestPayroll.Standard());

        Assert.Equal(3_700m, payslip.TotalAllowances);
        Assert.Equal(23_700m, payslip.GrossSalary);
        Assert.Equal(2, payslip.Allowances.Count);
        Assert.Equal(1_200m, payslip.Allowances.Single(a => a.Code == "TRANSPORT").Amount);
        Assert.Equal(2_500m, payslip.Allowances.Single(a => a.Code == "HOUSING").Amount);
    }

    [Fact]
    public void Zero_allowances_leave_gross_equal_to_base_salary()
    {
        var configuration = TestPayroll.Standard(allowances: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), configuration);

        Assert.Empty(payslip.Allowances);
        Assert.Equal(0m, payslip.TotalAllowances);
        Assert.Equal(20_000m, payslip.GrossSalary);
    }

    [Fact]
    public void Taxable_income_equals_gross_because_allowances_are_taxable()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), TestPayroll.Standard());

        Assert.Equal(payslip.GrossSalary, payslip.TaxableIncome);
    }

    [Fact]
    public void Progressive_tax_applies_each_rate_only_to_its_own_bracket()
    {
        // 25,000 taxable: 10,000 @ 0% + 10,000 @ 10% + 5,000 @ 20% = 2,000.
        var configuration = TestPayroll.Standard(
            insuranceRate: 0m,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 25_000m), configuration);

        Assert.Equal(2_000m, payslip.TotalIncomeTax);
        Assert.Equal(3, payslip.TaxBreakdown.Count);
        Assert.Equal(10_000m, payslip.TaxBreakdown[0].TaxableAmount);
        Assert.Equal(0m, payslip.TaxBreakdown[0].TaxAmount);
        Assert.Equal(10_000m, payslip.TaxBreakdown[1].TaxableAmount);
        Assert.Equal(1_000m, payslip.TaxBreakdown[1].TaxAmount);
        Assert.Equal(5_000m, payslip.TaxBreakdown[2].TaxableAmount);
        Assert.Equal(1_000m, payslip.TaxBreakdown[2].TaxAmount);
    }

    [Fact]
    public void Salary_exactly_on_the_first_bracket_boundary_is_not_taxed()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 10_000m), IsolatedConfiguration());

        Assert.Equal(0m, payslip.TotalIncomeTax);
        Assert.Equal(10_000m, payslip.TaxBreakdown[0].TaxableAmount);
        Assert.Equal(0m, payslip.TaxBreakdown[1].TaxableAmount);
    }

    [Fact]
    public void Salary_immediately_below_a_bracket_boundary_stays_in_the_lower_bracket()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 9_999.99m), IsolatedConfiguration());

        Assert.Equal(0m, payslip.TotalIncomeTax);
        Assert.Equal(9_999.99m, payslip.TaxBreakdown[0].TaxableAmount);
        Assert.Equal(0m, payslip.TaxBreakdown[1].TaxableAmount);
    }

    [Fact]
    public void Salary_immediately_above_a_bracket_boundary_taxes_only_the_excess()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 10_000.50m), IsolatedConfiguration());

        Assert.Equal(0.05m, payslip.TotalIncomeTax);
        Assert.Equal(0.50m, payslip.TaxBreakdown[1].TaxableAmount);
    }

    [Fact]
    public void Salary_exactly_on_the_second_bracket_boundary_taxes_the_whole_second_bracket()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), IsolatedConfiguration());

        Assert.Equal(1_000m, payslip.TotalIncomeTax);
        Assert.Equal(10_000m, payslip.TaxBreakdown[1].TaxableAmount);
        Assert.Equal(0m, payslip.TaxBreakdown[2].TaxableAmount);
    }

    [Fact]
    public void Salary_immediately_below_the_second_boundary_rounds_to_the_same_tax()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 19_999.99m), IsolatedConfiguration());

        // 9,999.99 * 10% = 999.999 -> 1,000.00 after half-away-from-zero rounding.
        Assert.Equal(1_000m, payslip.TotalIncomeTax);
    }

    [Fact]
    public void Salary_immediately_above_the_second_boundary_adds_a_negligible_amount()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000.01m), IsolatedConfiguration());

        // 1,000 + 0.01 * 20% = 1,000.002 -> 1,000.00.
        Assert.Equal(1_000m, payslip.TotalIncomeTax);
    }

    [Fact]
    public void Salary_above_the_final_bracket_is_taxed_across_all_brackets()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 50_000m), IsolatedConfiguration());

        // 0 + 1,000 + 30,000 * 20% = 7,000.
        Assert.Equal(7_000m, payslip.TotalIncomeTax);
    }

    [Fact]
    public void Multiple_brackets_are_summed_correctly()
    {
        var brackets = new[]
        {
            new TaxBracket(0m, 5_000m, 0m, "0 - 5,000"),
            new TaxBracket(5_000m, 10_000m, 0.05m, "5,000 - 10,000"),
            new TaxBracket(10_000m, 15_000m, 0.15m, "10,000 - 15,000"),
            new TaxBracket(15_000m, 25_000m, 0.25m, "15,000 - 25,000"),
            new TaxBracket(25_000m, null, 0.35m, "Above 25,000")
        };
        var configuration = IsolatedConfiguration(brackets);

        var payslip = Calculate(TestEmployees.Create(baseSalary: 30_000m), configuration);

        // 0 + 250 + 750 + 2,500 + 1,750 = 5,250.
        Assert.Equal(5_250m, payslip.TotalIncomeTax);
        Assert.Equal(5, payslip.TaxBreakdown.Count);
    }

    [Fact]
    public void Social_insurance_uses_base_salary_times_the_configured_rate()
    {
        var configuration = TestPayroll.Standard(
            insuranceRate: 0.11m,
            insuranceCap: 2_500m,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), configuration);

        Assert.Equal(20_000m, payslip.InsuranceBasis);
        Assert.Equal(0.11m, payslip.InsuranceRate);
        Assert.Equal(2_200m, payslip.SocialInsurance);
        Assert.False(payslip.InsuranceCapReached);
        Assert.Equal(2_500m, payslip.InsuranceCap);
    }

    [Fact]
    public void Social_insurance_is_capped_when_the_contribution_exceeds_the_cap()
    {
        var configuration = TestPayroll.Standard(
            insuranceRate: 0.11m,
            insuranceCap: 2_500m,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 30_000m), configuration);

        // 30,000 * 11% = 3,300 -> capped at 2,500.
        Assert.Equal(2_500m, payslip.SocialInsurance);
        Assert.True(payslip.InsuranceCapReached);
    }

    [Fact]
    public void Social_insurance_is_not_capped_when_the_contribution_equals_the_cap()
    {
        var configuration = TestPayroll.Standard(
            insuranceRate: 0.11m,
            insuranceCap: 2_750m,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 25_000m), configuration);

        Assert.Equal(2_750m, payslip.SocialInsurance);
        Assert.False(payslip.InsuranceCapReached);
    }

    [Fact]
    public void Insurance_cap_can_be_disabled()
    {
        var configuration = TestPayroll.Standard(
            insuranceRate: 0.11m,
            insuranceCap: null,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 30_000m), configuration);

        Assert.Equal(3_300m, payslip.SocialInsurance);
        Assert.Null(payslip.InsuranceCap);
        Assert.False(payslip.InsuranceCapReached);
    }

    [Fact]
    public void Other_deductions_are_itemised_and_subtracted()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), TestPayroll.Standard());

        Assert.Single(payslip.OtherDeductions);
        Assert.Equal(500m, payslip.TotalOtherDeductions);
        Assert.Equal(500m, payslip.OtherDeductions[0].Amount);
    }

    [Fact]
    public void Zero_other_deductions_are_supported()
    {
        var configuration = TestPayroll.Standard(otherDeductions: Array.Empty<PayrollComponent>());

        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), configuration);

        Assert.Empty(payslip.OtherDeductions);
        Assert.Equal(0m, payslip.TotalOtherDeductions);
    }

    [Fact]
    public void Net_salary_is_gross_minus_all_deductions()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 20_000m), TestPayroll.Standard());

        // Gross 23,700 - tax 1,740 - insurance 2,200 - other 500 = 19,260.
        Assert.Equal(23_700m, payslip.GrossSalary);
        Assert.Equal(1_740m, payslip.TotalIncomeTax);
        Assert.Equal(2_200m, payslip.SocialInsurance);
        Assert.Equal(500m, payslip.TotalOtherDeductions);
        Assert.Equal(19_260m, payslip.NetSalary);
    }

    [Fact]
    public void Tax_rounds_half_away_from_zero()
    {
        var brackets = new[]
        {
            new TaxBracket(0m, 10_000m, 0m, "0 - 10,000"),
            new TaxBracket(10_000m, null, 0.5m, "Above 10,000")
        };
        var configuration = IsolatedConfiguration(brackets);

        var payslip = Calculate(TestEmployees.Create(baseSalary: 10_000.01m), configuration);

        // 0.01 * 50% = 0.005 -> 0.01 (banker's rounding would give 0.00).
        Assert.Equal(0.01m, payslip.TotalIncomeTax);
        Assert.Equal(10_000.00m, payslip.NetSalary);
    }

    [Fact]
    public void Salary_is_rounded_to_two_decimals_before_calculation()
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: 10_000.005m), IsolatedConfiguration());

        Assert.Equal(10_000.01m, payslip.BaseSalary);
        Assert.Equal(10_000.01m, payslip.GrossSalary);
    }

    [Theory]
    [InlineData(12_345.67)]
    [InlineData(8_000)]
    [InlineData(33_333.33)]
    [InlineData(100_000)]
    public void Payslip_reconciles_and_every_component_has_at_most_two_decimals(double salary)
    {
        var payslip = Calculate(TestEmployees.Create(baseSalary: (decimal)salary), TestPayroll.Standard());

        Assert.Equal(
            payslip.GrossSalary - payslip.TotalIncomeTax - payslip.SocialInsurance - payslip.TotalOtherDeductions,
            payslip.NetSalary);

        foreach (var amount in AllMonetaryValues(payslip))
        {
            Assert.Equal(amount, decimal.Round(amount, 2));
        }
    }

    [Fact]
    public void Payslip_reports_the_requested_month_and_employee_details()
    {
        var employee = TestEmployees.Create(baseSalary: 20_000m, id: 42, fullName: "Nadia Hassan", department: "Engineering");

        var payslip = Calculate(employee, TestPayroll.Standard());

        Assert.Equal(42, payslip.EmployeeId);
        Assert.Equal("Nadia Hassan", payslip.EmployeeName);
        Assert.Equal("Engineering", payslip.Department);
        Assert.Equal("2026-03", payslip.PayrollMonth);
    }

    [Fact]
    public void Invalid_configuration_is_rejected_before_any_calculation()
    {
        var configuration = TestPayroll.Standard(brackets: new[]
        {
            new TaxBracket(0m, 10_000m, 0m, "0 - 10,000"),
            new TaxBracket(12_000m, null, 0.10m, "Above 12,000")
        });

        Assert.Throws<InvalidPayrollConfigurationException>(
            () => PayrollCalculator.Calculate(TestEmployees.Create(), March2026, configuration));
    }

    [Fact]
    public void Calculator_does_not_require_a_database_or_clock()
    {
        // Compile-time proof: the calculator is a static, side-effect-free function.
        var payslip = PayrollCalculator.Calculate(
            TestEmployees.Create(baseSalary: 1_000m),
            March2026,
            TestPayroll.Standard());

        Assert.Equal(1_000m, payslip.BaseSalary);
    }

    private static PayrollConfiguration IsolatedConfiguration(IReadOnlyList<TaxBracket>? brackets = null)
        => TestPayroll.Standard(
            insuranceRate: 0m,
            insuranceCap: null,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>(),
            brackets: brackets);

    private static PayslipDto Calculate(
        Employee employee,
        PayrollConfiguration configuration)
        => PayrollCalculator.Calculate(employee, March2026, configuration);

    private static IEnumerable<decimal> AllMonetaryValues(PayslipDto payslip)
    {
        yield return payslip.BaseSalary;
        yield return payslip.TotalAllowances;
        yield return payslip.GrossSalary;
        yield return payslip.TaxableIncome;
        yield return payslip.TotalIncomeTax;
        yield return payslip.InsuranceBasis;
        yield return payslip.SocialInsurance;
        yield return payslip.TotalOtherDeductions;
        yield return payslip.NetSalary;

        foreach (var allowance in payslip.Allowances)
        {
            yield return allowance.Amount;
        }

        foreach (var deduction in payslip.OtherDeductions)
        {
            yield return deduction.Amount;
        }

        foreach (var row in payslip.TaxBreakdown)
        {
            yield return row.TaxableAmount;
            yield return row.TaxAmount;
        }
    }
}
