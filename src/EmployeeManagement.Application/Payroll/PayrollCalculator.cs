using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Domain.Payroll;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.Payroll;

/// <summary>
/// Pure payroll calculation: takes an employee, a period and validated configuration, and returns
/// a fully itemised payslip. It has no dependency on HTTP, EF Core, the database or the UI, which
/// makes every rule directly unit-testable.
///
/// Rounding policy
/// ---------------
/// All arithmetic uses <see cref="decimal"/> at full precision. Each monetary component is then
/// rounded once to two decimals with <see cref="MidpointRounding.AwayFromZero"/>, and the totals
/// are built from those rounded components. Net is therefore exactly
/// gross - tax - insurance - deductions, with no rounding drift between the displayed figures
/// and the final amount.
/// </summary>
public static class PayrollCalculator
{
    public static PayslipDto Calculate(Employee employee, PayrollMonth month, PayrollConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(configuration);

        configuration.Validate();

        var baseSalary = Money.Round(employee.BaseMonthlySalary);

        var allowances = configuration.Allowances
            .Select(component => new PayrollComponentDto(
                component.Code,
                component.Description,
                Money.Round(component.Amount)))
            .ToList();

        var totalAllowances = Money.Round(allowances.Sum(component => component.Amount));
        var grossSalary = Money.Round(baseSalary + totalAllowances);

        // Assumption (documented in the README): allowances are taxable, so taxable income = gross.
        var taxableIncome = grossSalary;

        var taxBreakdown = BuildTaxBreakdown(taxableIncome, configuration.TaxBrackets);
        var totalIncomeTax = Money.Round(taxBreakdown.Sum(row => row.TaxAmount));

        var insuranceRate = configuration.InsuranceRate;
        var insuranceBasis = baseSalary;
        var uncappedContribution = insuranceBasis * insuranceRate;
        var capReached = configuration.InsuranceCap is { } cap && uncappedContribution > cap;
        var socialInsurance = Money.Round(capReached ? configuration.InsuranceCap!.Value : uncappedContribution);

        var otherDeductions = configuration.OtherDeductions
            .Select(component => new PayrollComponentDto(
                component.Code,
                component.Description,
                Money.Round(component.Amount)))
            .ToList();

        var totalOtherDeductions = Money.Round(otherDeductions.Sum(component => component.Amount));

        var netSalary = Money.Round(grossSalary - totalIncomeTax - socialInsurance - totalOtherDeductions);

        return new PayslipDto(
            EmployeeId: employee.Id,
            EmployeeName: employee.FullName,
            Department: employee.Department,
            PayrollMonth: month.ToString(),
            BaseSalary: baseSalary,
            Allowances: allowances,
            TotalAllowances: totalAllowances,
            GrossSalary: grossSalary,
            TaxableIncome: taxableIncome,
            TaxBreakdown: taxBreakdown,
            TotalIncomeTax: totalIncomeTax,
            InsuranceRate: insuranceRate,
            InsuranceBasis: insuranceBasis,
            InsuranceCap: configuration.InsuranceCap,
            InsuranceCapReached: capReached,
            SocialInsurance: socialInsurance,
            OtherDeductions: otherDeductions,
            TotalOtherDeductions: totalOtherDeductions,
            NetSalary: netSalary);
    }

    /// <summary>
    /// Marginal progressive tax: each rate applies only to the slice of income inside its bracket,
    /// so reaching a higher bracket never retroactively taxes the whole salary.
    /// </summary>
    private static List<TaxBracketBreakdownDto> BuildTaxBreakdown(
        decimal taxableIncome,
        IReadOnlyList<TaxBracket> brackets)
    {
        var rows = new List<TaxBracketBreakdownDto>(brackets.Count);

        foreach (var bracket in brackets.OrderBy(b => b.FromAmount))
        {
            var taxablePortion = bracket.TaxablePortionOf(taxableIncome);
            var taxAmount = Money.Round(taxablePortion * bracket.Rate);

            rows.Add(new TaxBracketBreakdownDto(
                Label: bracket.Label,
                FromAmount: bracket.FromAmount,
                ToAmount: bracket.ToAmount,
                Rate: bracket.Rate,
                TaxableAmount: Money.Round(taxablePortion),
                TaxAmount: taxAmount));
        }

        return rows;
    }
}
