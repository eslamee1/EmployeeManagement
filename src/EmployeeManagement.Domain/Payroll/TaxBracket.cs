namespace EmployeeManagement.Domain.Payroll;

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
