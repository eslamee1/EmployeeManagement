using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Validators;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.UnitTests.Fakes;
using Xunit;

namespace EmployeeManagement.UnitTests.Validation;

public sealed class EmployeeValidatorTests
{
    private static readonly DateOnly Today = new(2026, 11, 15);

    [Fact]
    public void Valid_employee_passes_validation()
    {
        var result = Validate(ValidRequest());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Full_name_is_required(string? fullName)
    {
        var result = Validate(ValidRequest() with { FullName = fullName! });

        AssertHasError(result, nameof(EmployeeRequest.FullName));
    }

    [Fact]
    public void Full_name_longer_than_100_characters_is_rejected()
    {
        var result = Validate(ValidRequest() with { FullName = new string('a', 101) });

        AssertHasError(result, nameof(EmployeeRequest.FullName));
    }

    [Fact]
    public void Full_name_of_exactly_100_characters_is_accepted()
    {
        var result = Validate(ValidRequest() with { FullName = "Jane " + new string('a', 95) });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("Al")]
    [InlineData("A")]
    public void Full_name_shorter_than_three_characters_is_rejected(string fullName)
    {
        var result = Validate(ValidRequest() with { FullName = fullName });

        AssertHasError(result, nameof(EmployeeRequest.FullName));
    }

    [Fact]
    public void Single_word_full_name_is_rejected()
    {
        var result = Validate(ValidRequest() with { FullName = "Cher" });

        AssertHasError(result, nameof(EmployeeRequest.FullName));
    }

    [Fact]
    public void Full_name_with_digits_is_rejected()
    {
        var result = Validate(ValidRequest() with { FullName = "Jane Doe2" });

        AssertHasError(result, nameof(EmployeeRequest.FullName));
    }

    [Theory]
    [InlineData("Anne-Marie O'Neill")]
    [InlineData("Jana Novák")]
    public void Full_name_with_hyphen_apostrophe_or_diacritics_is_accepted(string fullName)
    {
        var result = Validate(ValidRequest() with { FullName = fullName });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Job_title_shorter_than_two_characters_is_rejected()
    {
        var result = Validate(ValidRequest() with { JobTitle = "X" });

        AssertHasError(result, nameof(EmployeeRequest.JobTitle));
    }

    [Fact]
    public void Department_shorter_than_two_characters_is_rejected()
    {
        var result = Validate(ValidRequest() with { Department = "R" });

        AssertHasError(result, nameof(EmployeeRequest.Department));
    }

    [Fact]
    public void Hire_date_before_1900_is_rejected()
    {
        var result = Validate(ValidRequest() with { HireDate = new DateOnly(1899, 12, 31) });

        AssertHasError(result, nameof(EmployeeRequest.HireDate));
    }

    [Fact]
    public void Email_with_consecutive_dots_is_rejected()
    {
        var result = Validate(ValidRequest() with { Email = "jane..doe@example.com" });

        AssertHasError(result, nameof(EmployeeRequest.Email));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Email_is_required(string? email)
    {
        var result = Validate(ValidRequest() with { Email = email! });

        AssertHasError(result, nameof(EmployeeRequest.Email));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("a@b")]
    [InlineData("a b@example.com")]
    [InlineData("Name <jane@example.com>")]
    [InlineData("@example.com")]
    public void Invalid_email_format_is_rejected(string email)
    {
        var result = Validate(ValidRequest() with { Email = email });

        AssertHasError(result, nameof(EmployeeRequest.Email));
    }

    [Fact]
    public void Email_is_normalised_to_lower_case_without_whitespace()
    {
        Assert.Equal("jane.doe@example.com", EmployeeValidator.NormalizeEmail("  Jane.Doe@Example.COM "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Job_title_is_required(string? jobTitle)
    {
        var result = Validate(ValidRequest() with { JobTitle = jobTitle! });

        AssertHasError(result, nameof(EmployeeRequest.JobTitle));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Department_is_required(string? department)
    {
        var result = Validate(ValidRequest() with { Department = department! });

        AssertHasError(result, nameof(EmployeeRequest.Department));
    }

    [Fact]
    public void Future_hire_date_is_rejected()
    {
        var result = Validate(ValidRequest() with { HireDate = Today.AddDays(1) });

        AssertHasError(result, nameof(EmployeeRequest.HireDate));
    }

    [Fact]
    public void Hire_date_today_is_accepted()
    {
        var result = Validate(ValidRequest() with { HireDate = Today });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Missing_hire_date_is_rejected()
    {
        var result = Validate(ValidRequest() with { HireDate = default });

        AssertHasError(result, nameof(EmployeeRequest.HireDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-25000)]
    public void Salary_must_be_greater_than_zero(decimal salary)
    {
        var result = Validate(ValidRequest() with { BaseMonthlySalary = salary });

        AssertHasError(result, nameof(EmployeeRequest.BaseMonthlySalary));
    }

    [Fact]
    public void Salary_with_more_than_two_decimals_is_rejected()
    {
        var result = Validate(ValidRequest() with { BaseMonthlySalary = 1_000.001m });

        AssertHasError(result, nameof(EmployeeRequest.BaseMonthlySalary));
    }

    [Fact]
    public void Invalid_status_is_rejected()
    {
        var result = Validate(ValidRequest() with { Status = (EmployeeStatus)99 });

        AssertHasError(result, nameof(EmployeeRequest.Status));
    }

    [Fact]
    public void All_field_errors_are_reported_together()
    {
        var request = new EmployeeRequest("", "", "", "", default, 0m, (EmployeeStatus)99);

        var result = Validate(request);

        Assert.False(result.IsValid);
        Assert.Equal(7, result.Errors.Count);
    }

    [Fact]
    public void Surrounding_whitespace_does_not_invalidate_required_text_fields()
    {
        var request = ValidRequest() with
        {
            FullName = "  Jane Doe  ",
            JobTitle = "  Engineer  ",
            Department = "  Engineering  "
        };

        Assert.True(Validate(request).IsValid);
    }

    private static ValidationResult Validate(EmployeeRequest request)
        => new EmployeeValidator(new FixedClock(Today)).Validate(request);

    private static void AssertHasError(ValidationResult result, string field)
    {
        Assert.False(result.IsValid);
        Assert.True(
            result.Errors.ContainsKey(field),
            $"Expected an error for '{field}', but got: {string.Join(", ", result.Errors.Keys)}");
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
