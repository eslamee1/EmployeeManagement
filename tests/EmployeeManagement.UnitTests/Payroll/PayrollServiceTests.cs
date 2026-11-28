using EmployeeManagement.Application.Payroll;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Payroll;
using EmployeeManagement.UnitTests.Fakes;
using Xunit;

namespace EmployeeManagement.UnitTests.Payroll;

public sealed class PayrollServiceTests
{
    [Fact]
    public async Task Inactive_employee_is_rejected_with_a_business_error()
    {
        var repository = new FakeEmployeeRepository()
            .Seed(TestEmployees.Create(id: 7, status: EmployeeStatus.Inactive));
        var service = CreateService(repository);

        var exception = await Assert.ThrowsAsync<InactiveEmployeeException>(
            () => service.GeneratePayslipAsync(7, "2026-03"));

        Assert.Equal(7, exception.EmployeeId);
    }

    [Fact]
    public async Task Missing_employee_returns_not_found()
    {
        var service = CreateService(new FakeEmployeeRepository());

        await Assert.ThrowsAsync<EmployeeNotFoundException>(
            () => service.GeneratePayslipAsync(404, "2026-03"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("2026-3")]
    [InlineData("26-03")]
    [InlineData("2026/03")]
    [InlineData("March 2026")]
    public async Task Invalid_month_format_is_rejected(string? month)
    {
        var repository = new FakeEmployeeRepository().Seed(TestEmployees.Create(id: 1));
        var service = CreateService(repository);

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.GeneratePayslipAsync(1, month));

        Assert.True(exception.Errors.ContainsKey("month"));
    }

    [Fact]
    public async Task Valid_month_is_used_and_normalised_in_the_payslip()
    {
        var repository = new FakeEmployeeRepository().Seed(TestEmployees.Create(id: 1, baseSalary: 20_000m));
        var service = CreateService(repository);

        var payslip = await service.GeneratePayslipAsync(1, " 2026-03 ");

        Assert.Equal("2026-03", payslip.PayrollMonth);
    }

    [Fact]
    public async Task Payroll_uses_the_configuration_provider()
    {
        var repository = new FakeEmployeeRepository().Seed(TestEmployees.Create(id: 1, baseSalary: 20_000m));
        var configuration = TestPayroll.Standard(
            insuranceRate: 0.05m,
            insuranceCap: null,
            allowances: Array.Empty<PayrollComponent>(),
            otherDeductions: Array.Empty<PayrollComponent>());
        var service = CreateService(repository, configuration);

        var payslip = await service.GeneratePayslipAsync(1, "2026-03");

        Assert.Equal(1_000m, payslip.SocialInsurance);
        Assert.Equal(20_000m, payslip.GrossSalary);
    }

    private static PayrollService CreateService(
        FakeEmployeeRepository repository,
        PayrollConfiguration? configuration = null)
        => new(
            repository,
            new FixedPayrollConfigurationProvider(configuration ?? TestPayroll.Standard()));
}
