using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Employees;
using EmployeeManagement.Application.Validators;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.UnitTests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EmployeeManagement.UnitTests.Employees;

public sealed class EmployeeServiceTests
{
    private static readonly DateOnly Today = new(2026, 11, 15);

    [Fact]
    public async Task Create_trims_text_fields_and_normalises_the_email()
    {
        var repository = new FakeEmployeeRepository();
        var service = CreateService(repository);

        var created = await service.CreateAsync(ValidRequest() with
        {
            FullName = "  Jane Doe  ",
            Email = "  Jane.Doe@Example.COM ",
            JobTitle = "  Engineer ",
            Department = " Engineering  "
        });

        Assert.Equal("Jane Doe", created.FullName);
        Assert.Equal("jane.doe@example.com", created.Email);
        Assert.Equal("Engineer", created.JobTitle);
        Assert.Equal("Engineering", created.Department);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Create_rejects_a_duplicate_email_as_a_conflict()
    {
        var repository = new FakeEmployeeRepository()
            .Seed(TestEmployees.Create(id: 1, email: "jane.doe@example.com"));
        var service = CreateService(repository);

        await Assert.ThrowsAsync<DuplicateEmailException>(() => service.CreateAsync(ValidRequest()));
    }

    [Fact]
    public async Task Update_allows_the_employee_to_keep_their_own_email()
    {
        var repository = new FakeEmployeeRepository()
            .Seed(TestEmployees.Create(id: 3, email: "jane.doe@example.com"));
        var service = CreateService(repository);

        var updated = await service.UpdateAsync(3, ValidRequest());

        Assert.Equal("jane.doe@example.com", updated.Email);
    }

    [Fact]
    public async Task Update_rejects_an_email_used_by_another_employee()
    {
        var repository = new FakeEmployeeRepository().Seed(
            TestEmployees.Create(id: 3, email: "jane.doe@example.com"),
            TestEmployees.Create(id: 4, email: "taken@example.com"));
        var service = CreateService(repository);

        var exception = await Assert.ThrowsAsync<DuplicateEmailException>(
            () => service.UpdateAsync(3, ValidRequest() with { Email = "TAKEN@example.com" }));

        Assert.Equal("taken@example.com", exception.Email);
    }

    [Fact]
    public async Task Update_changes_the_employee()
    {
        var repository = new FakeEmployeeRepository().Seed(TestEmployees.Create(id: 3, baseSalary: 10_000m));
        var service = CreateService(repository);

        var updated = await service.UpdateAsync(3, ValidRequest() with { BaseMonthlySalary = 30_000m });

        Assert.Equal(3, updated.Id);
        Assert.Equal(30_000m, updated.BaseMonthlySalary);
    }

    [Fact]
    public async Task Update_throws_when_the_employee_does_not_exist()
    {
        var service = CreateService(new FakeEmployeeRepository());

        await Assert.ThrowsAsync<EmployeeNotFoundException>(
            () => service.UpdateAsync(99, ValidRequest()));
    }

    [Fact]
    public async Task Delete_throws_when_the_employee_does_not_exist()
    {
        var service = CreateService(new FakeEmployeeRepository());

        await Assert.ThrowsAsync<EmployeeNotFoundException>(() => service.DeleteAsync(99));
    }

    [Fact]
    public async Task Delete_removes_the_employee()
    {
        var repository = new FakeEmployeeRepository().Seed(TestEmployees.Create(id: 2));
        var service = CreateService(repository);

        await service.DeleteAsync(2);

        Assert.Empty(repository.Items);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Page_number_below_one_is_rejected(int pageNumber)
    {
        var service = CreateService(new FakeEmployeeRepository());

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.GetEmployeesAsync(new EmployeeQuery { PageNumber = pageNumber }));

        Assert.True(exception.Errors.ContainsKey("pageNumber"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Page_size_outside_the_allowed_range_is_rejected(int pageSize)
    {
        var service = CreateService(new FakeEmployeeRepository());

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.GetEmployeesAsync(new EmployeeQuery { PageSize = pageSize }));

        Assert.True(exception.Errors.ContainsKey("pageSize"));
    }

    [Fact]
    public async Task Listing_returns_the_requested_page_with_totals()
    {
        var repository = new FakeEmployeeRepository().Seed(
            TestEmployees.Create(id: 1, fullName: "Ana One"),
            TestEmployees.Create(id: 2, fullName: "Ben Two"),
            TestEmployees.Create(id: 3, fullName: "Cara Three"),
            TestEmployees.Create(id: 4, fullName: "Dan Four"),
            TestEmployees.Create(id: 5, fullName: "Eve Five"));
        var service = CreateService(repository);

        var page = await service.GetEmployeesAsync(new EmployeeQuery { PageNumber = 2, PageSize = 2 });

        Assert.Equal(5, page.TotalCount);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal(2, page.PageNumber);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal("Cara Three", page.Items[0].FullName);
    }

    [Fact]
    public async Task Listing_filters_by_search_department_and_status()
    {
        var repository = new FakeEmployeeRepository().Seed(
            TestEmployees.Create(id: 1, fullName: "Ana One", department: "Engineering"),
            TestEmployees.Create(id: 2, fullName: "Ben Two", department: "Finance", status: EmployeeStatus.Inactive),
            TestEmployees.Create(id: 3, fullName: "Cara Three", department: "Engineering", status: EmployeeStatus.Inactive));
        var service = CreateService(repository);

        var result = await service.GetEmployeesAsync(new EmployeeQuery
        {
            Search = "an",
            Department = "Engineering",
            Status = EmployeeStatus.Active
        });

        Assert.Single(result.Items);
        Assert.Equal("Ana One", result.Items[0].FullName);
    }

    [Fact]
    public async Task Departments_are_distinct_and_sorted()
    {
        var repository = new FakeEmployeeRepository().Seed(
            TestEmployees.Create(id: 1, department: "Finance"),
            TestEmployees.Create(id: 2, department: "Engineering"),
            TestEmployees.Create(id: 3, department: "Finance"));
        var service = CreateService(repository);

        var departments = await service.GetDepartmentsAsync();

        Assert.Equal(new[] { "Engineering", "Finance" }, departments);
    }

    private static EmployeeService CreateService(FakeEmployeeRepository repository)
    {
        var clock = new FixedClock(Today);
        return new EmployeeService(
            repository,
            new EmployeeValidator(clock),
            clock,
            NullLogger<EmployeeService>.Instance);
    }

    private static EmployeeRequest ValidRequest() => new(
        FullName: "Jane Doe",
        Email: "jane.doe@example.com",
        JobTitle: "Engineer",
        Department: "Engineering",
        HireDate: new DateOnly(2024, 1, 15),
        BaseMonthlySalary: 20_000m,
        Status: EmployeeStatus.Active);
}
