using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Application.Configuration;

/// <summary>
/// Shape of the "Payroll" configuration section. Kept separate from the domain model so the
/// storage format can evolve without touching business rules.
/// </summary>
public sealed class PayrollOptions
{
    public const string SectionName = "Payroll";

    public List<TaxBracketOption> TaxBrackets { get; set; } = new();

    /// <summary>Fraction, e.g. 0.11 for 11%.</summary>
    public decimal InsuranceRate { get; set; }

    /// <summary>Optional maximum monthly insurance contribution. Null disables the cap.</summary>
    public decimal? InsuranceCap { get; set; }

    public List<PayrollComponentOption> Allowances { get; set; } = new();

    public List<PayrollComponentOption> OtherDeductions { get; set; } = new();

    public PayrollConfiguration ToDomainConfiguration() => new(
        TaxBrackets
            .Select(bracket => new TaxBracket(bracket.FromAmount, bracket.ToAmount, bracket.Rate, bracket.Label))
            .ToList(),
        InsuranceRate,
        InsuranceCap,
        Allowances
            .Select(component => new PayrollComponent(component.Code, component.Description, component.Amount))
            .ToList(),
        OtherDeductions
            .Select(component => new PayrollComponent(component.Code, component.Description, component.Amount))
            .ToList());

    public sealed class TaxBracketOption
    {
        public decimal FromAmount { get; set; }

        public decimal? ToAmount { get; set; }

        /// <summary>Fraction, e.g. 0.10 for 10%.</summary>
        public decimal Rate { get; set; }

        public string Label { get; set; } = string.Empty;
    }

    public sealed class PayrollComponentOption
    {
        public string Code { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
