using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Payroll;
using EmployeeManagement.UnitTests.Fakes;
using Xunit;

namespace EmployeeManagement.UnitTests.Payroll;

public sealed class PayrollConfigurationTests
{
    public static TheoryData<string, PayrollConfiguration> InvalidConfigurations => new()
    {
        {
            "gap between brackets",
            Build(brackets: new[]
            {
                new TaxBracket(0m, 10_000m, 0m, "0 - 10,000"),
                new TaxBracket(12_000m, null, 0.10m, "Above 12,000")
            })
        },
        {
            "overlapping brackets",
            Build(brackets: new[]
            {
                new TaxBracket(0m, 10_000m, 0m, "0 - 10,000"),
                new TaxBracket(9_000m, null, 0.10m, "Above 9,000")
            })
        },
        {
            "first bracket does not start at zero",
            Build(brackets: new[]
            {
                new TaxBracket(5_000m, 10_000m, 0m, "5,000 - 10,000"),
                new TaxBracket(10_000m, null, 0.10m, "Above 10,000")
            })
        },
        {
            "final bracket is closed",
            Build(brackets: new[]
            {
                new TaxBracket(0m, 10_000m, 0m, "0 - 10,000")
            })
        },
        {
            "no brackets",
            Build(brackets: Array.Empty<TaxBracket>())
        },
        {
            "negative tax rate",
            Build(brackets: new[]
            {
                new TaxBracket(0m, null, -0.10m, "All income")
            })
        },
        {
            "tax rate above one",
            Build(brackets: new[]
            {
                new TaxBracket(0m, null, 1.10m, "All income")
            })
        },
        {
            "negative insurance rate",
            Build(insuranceRate: -0.01m)
        },
        {
            "insurance rate above one",
            Build(insuranceRate: 1.01m)
        },
        {
            "negative insurance cap",
            Build(insuranceCap: -1m)
        },
        {
            "negative allowance",
            Build(allowances: new[] { new PayrollComponent("BAD", "Bad", -100m) })
        },
        {
            "negative other deduction",
            Build(otherDeductions: new[] { new PayrollComponent("BAD", "Bad", -100m) })
        },
        {
            "duplicate component codes",
            Build(allowances: new[]
            {
                new PayrollComponent("TRANSPORT", "Transport", 100m),
                new PayrollComponent("transport", "Transport again", 100m)
            })
        },
        {
            "empty component code",
            Build(allowances: new[] { new PayrollComponent(" ", "Nameless", 100m) })
        }
    };

    [Theory]
    [MemberData(nameof(InvalidConfigurations))]
    public void Invalid_configuration_throws_with_a_clear_message(string scenario, PayrollConfiguration configuration)
    {
        var exception = Assert.Throws<InvalidPayrollConfigurationException>(configuration.Validate);

        Assert.False(string.IsNullOrWhiteSpace(exception.Message), $"Scenario '{scenario}' should explain the problem.");
    }

    [Fact]
    public void Sample_configuration_is_valid()
    {
        TestPayroll.Standard().Validate();
    }

    [Fact]
    public void Zero_insurance_rate_and_no_cap_are_allowed()
    {
        Build(insuranceRate: 0m, insuranceCap: null).Validate();
    }

    [Fact]
    public void A_cap_of_zero_is_allowed()
    {
        Build(insuranceCap: 0m).Validate();
    }

    private static PayrollConfiguration Build(
        decimal insuranceRate = 0.11m,
        decimal? insuranceCap = 2_500m,
        IReadOnlyList<TaxBracket>? brackets = null,
        IReadOnlyList<PayrollComponent>? allowances = null,
        IReadOnlyList<PayrollComponent>? otherDeductions = null)
        => TestPayroll.Standard(insuranceRate, insuranceCap, allowances, otherDeductions, brackets);
}
