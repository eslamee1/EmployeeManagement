using EmployeeManagement.Domain.Exceptions;

namespace EmployeeManagement.Domain.ValueObjects;

/// <summary>
/// A calendar month used as the payroll period. Always normalised to <c>yyyy-MM</c>.
/// </summary>
public readonly record struct PayrollMonth : IComparable<PayrollMonth>
{
    public int Year { get; }

    public int Month { get; }

    private PayrollMonth(int year, int month)
    {
        Year = year;
        Month = month;
    }

    public static PayrollMonth Parse(string? value)
    {
        if (!TryParse(value, out var month))
        {
            throw new ValidationException(
                "month",
                "Payroll month must be in yyyy-MM format with a valid year and month (for example 2026-03).");
        }

        return month;
    }

    public static bool TryParse(string? value, out PayrollMonth month)
    {
        month = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var candidate = value.Trim();

        // Strict shape: exactly yyyy-MM, no extra whitespace or separators.
        if (candidate.Length != 7 || candidate[4] != '-')
        {
            return false;
        }

        if (!int.TryParse(candidate.AsSpan(0, 4), out var year) ||
            !int.TryParse(candidate.AsSpan(5, 2), out var monthNumber))
        {
            return false;
        }

        if (year is < 1 or > 9999 || monthNumber is < 1 or > 12)
        {
            return false;
        }

        month = new PayrollMonth(year, monthNumber);
        return true;
    }

    public DateOnly ToFirstDayOfMonth() => new(Year, Month, 1);

    public int CompareTo(PayrollMonth other)
    {
        var yearComparison = Year.CompareTo(other.Year);
        return yearComparison != 0 ? yearComparison : Month.CompareTo(other.Month);
    }

    public override string ToString() => $"{Year:D4}-{Month:D2}";
}
