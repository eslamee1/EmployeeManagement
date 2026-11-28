using EmployeeManagement.Domain.Exceptions;

namespace EmployeeManagement.Domain.Payroll;

/// <summary>
/// The complete, validated set of parameters that drive a payroll run.
/// Instances come from configuration (appsettings / environment), never from hardcoded logic.
/// </summary>
public sealed record PayrollConfiguration(
    IReadOnlyList<TaxBracket> TaxBrackets,
    decimal InsuranceRate,
    decimal? InsuranceCap,
    IReadOnlyList<PayrollComponent> Allowances,
    IReadOnlyList<PayrollComponent> OtherDeductions)
{
    /// <summary>
    /// Fails fast with a descriptive business error when the configuration cannot produce a
    /// meaningful payslip. Called before every calculation so bad configuration never
    /// silently produces a wrong salary.
    /// </summary>
    public void Validate()
    {
        ValidateBrackets(TaxBrackets);

        if (InsuranceRate is < 0m or > 1m)
        {
            throw new InvalidPayrollConfigurationException(
                "Payroll:InsuranceRate must be a fraction between 0 and 1 (for example 0.11 for 11%).");
        }

        if (InsuranceCap is < 0m)
        {
            throw new InvalidPayrollConfigurationException(
                "Payroll:InsuranceCap cannot be negative. Omit the value to disable the cap.");
        }

        ValidateComponents(Allowances, "allowance");
        ValidateComponents(OtherDeductions, "other deduction");
    }

    private static void ValidateBrackets(IReadOnlyList<TaxBracket>? brackets)
    {
        if (brackets is null || brackets.Count == 0)
        {
            throw new InvalidPayrollConfigurationException("At least one tax bracket must be configured.");
        }

        var ordered = brackets.OrderBy(b => b.FromAmount).ToList();

        if (ordered[0].FromAmount != 0m)
        {
            throw new InvalidPayrollConfigurationException("The first tax bracket must start at 0.");
        }

        if (!ordered[^1].IsOpenEnded)
        {
            throw new InvalidPayrollConfigurationException(
                "The last tax bracket must be open-ended (no ToAmount).");
        }

        for (var i = 0; i < ordered.Count; i++)
        {
            var bracket = ordered[i];

            if (bracket.FromAmount < 0m)
            {
                throw new InvalidPayrollConfigurationException("Tax bracket thresholds cannot be negative.");
            }

            if (bracket.Rate is < 0m or > 1m)
            {
                throw new InvalidPayrollConfigurationException(
                    $"Tax bracket '{bracket.Label}' has an invalid rate. Rates are fractions between 0 and 1.");
            }

            if (bracket.ToAmount is { } upper && upper <= bracket.FromAmount)
            {
                throw new InvalidPayrollConfigurationException(
                    $"Tax bracket '{bracket.Label}' must have an upper bound greater than its lower bound.");
            }

            if (i == 0)
            {
                continue;
            }

            var previous = ordered[i - 1];

            if (!previous.IsOpenEnded && previous.ToAmount!.Value != bracket.FromAmount)
            {
                throw new InvalidPayrollConfigurationException(
                    $"Tax brackets must be contiguous and must not overlap or leave gaps (around '{bracket.Label}').");
            }

            if (previous.IsOpenEnded)
            {
                throw new InvalidPayrollConfigurationException(
                    "Only the last tax bracket may be open-ended.");
            }
        }
    }

    private static void ValidateComponents(IReadOnlyList<PayrollComponent>? components, string kind)
    {
        if (components is null)
        {
            return;
        }

        var duplicateCode = components
            .GroupBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicateCode is not null)
        {
            throw new InvalidPayrollConfigurationException(
                $"Duplicate {kind} code '{duplicateCode.Key}' in payroll configuration.");
        }

        foreach (var component in components)
        {
            if (string.IsNullOrWhiteSpace(component.Code))
            {
                throw new InvalidPayrollConfigurationException($"Every {kind} must have a non-empty code.");
            }

            if (component.Amount < 0m)
            {
                throw new InvalidPayrollConfigurationException(
                    $"The {kind} '{component.Code}' has a negative amount. Use a separate deduction instead.");
            }
        }
    }
}
