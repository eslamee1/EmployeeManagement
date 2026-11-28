using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.ValueObjects;
using Xunit;

namespace EmployeeManagement.UnitTests.Payroll;

public sealed class PayrollMonthTests
{
    [Theory]
    [InlineData("2026-03", 2026, 3)]
    [InlineData("2026-12", 2026, 12)]
    [InlineData("1999-01", 1999, 1)]
    [InlineData(" 2026-07 ", 2026, 7)]
    public void Valid_months_are_parsed(string input, int year, int month)
    {
        var parsed = PayrollMonth.Parse(input);

        Assert.Equal(year, parsed.Year);
        Assert.Equal(month, parsed.Month);
    }

    [Fact]
    public void ToString_returns_the_normalised_yyyy_mm_format()
    {
        Assert.Equal("2026-03", PayrollMonth.Parse("2026-03").ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("2026-1")]
    [InlineData("2026-001")]
    [InlineData("0000-01")]
    [InlineData("2026/03")]
    [InlineData("03-2026")]
    [InlineData("2026-03-01")]
    public void Invalid_months_are_rejected(string? input)
    {
        Assert.False(PayrollMonth.TryParse(input, out _));
        Assert.Throws<ValidationException>(() => PayrollMonth.Parse(input));
    }

    [Fact]
    public void Months_compare_chronologically()
    {
        Assert.True(PayrollMonth.Parse("2026-03").CompareTo(PayrollMonth.Parse("2026-02")) > 0);
        Assert.True(PayrollMonth.Parse("2027-01").CompareTo(PayrollMonth.Parse("2026-12")) > 0);
        Assert.Equal(0, PayrollMonth.Parse("2026-03").CompareTo(PayrollMonth.Parse("2026-03")));
    }

    [Fact]
    public void Month_can_be_converted_to_the_first_day_of_the_period()
    {
        Assert.Equal(new DateOnly(2026, 3, 1), PayrollMonth.Parse("2026-03").ToFirstDayOfMonth());
    }
}
