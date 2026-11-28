namespace EmployeeManagement.Domain.Payroll;

/// <summary>
/// One progressive tax band. <see cref="FromAmount"/> is inclusive, <see cref="ToAmount"/> is exclusive.
/// A <c>null</c> <see cref="ToAmount"/> marks the final, open-ended bracket.
/// </summary>
public sealed record TaxBracket(decimal FromAmount, decimal? ToAmount, decimal Rate, string Label)
{
    public bool IsOpenEnded => ToAmount is null;

    public decimal TaxablePortionOf(decimal taxableIncome)
    {
        if (taxableIncome <= FromAmount)
        {
            return 0m;
        }

        var upper = ToAmount ?? taxableIncome;
        var effectiveUpper = Math.Min(taxableIncome, upper);
        return Math.Max(0m, effectiveUpper - FromAmount);
    }
}
