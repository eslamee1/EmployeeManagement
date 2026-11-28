using EmployeeManagement.Domain.Payroll;

namespace EmployeeManagement.Application.Configuration;

public sealed class PayrollOptions
{
    public const string SectionName = "Payroll";

    public List<TaxBracketOption> TaxBrackets { get; set; } = new();

    public decimal InsuranceRate { get; set; }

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
