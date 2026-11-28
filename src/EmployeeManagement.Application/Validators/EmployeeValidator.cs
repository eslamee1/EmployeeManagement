using System.Net.Mail;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Application.Validators;

/// <summary>
/// Pure request validation for employee create/update. The client validates too, but the API
/// never trusts it: every field rule is re-checked here before anything is persisted.
/// Uniqueness is a persistence concern and is enforced by <c>EmployeeService</c> (409 Conflict)
/// plus the database unique index, which closes the race-condition window.
/// </summary>
public sealed class EmployeeValidator
{
    public const int MaxFullNameLength = 100;
    public const int MaxJobTitleLength = 100;
    public const int MaxDepartmentLength = 100;
    public const int MaxEmailLength = 254;
    public const decimal MaxMonthlySalary = 1_000_000_000m;

    private readonly IClock _clock;

    public EmployeeValidator(IClock clock)
    {
        _clock = clock;
    }

    public ValidationResult Validate(EmployeeRequest request)
    {
        var result = new ValidationResult();

        ValidateFullName(request.FullName, result);
        ValidateEmail(request.Email, result);
        ValidateJobTitle(request.JobTitle, result);
        ValidateDepartment(request.Department, result);
        ValidateHireDate(request.HireDate, result);
        ValidateSalary(request.BaseMonthlySalary, result);
        ValidateStatus(request.Status, result);

        return result;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static void ValidateFullName(string? fullName, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            result.AddError(nameof(EmployeeRequest.FullName), "Full name is required.");
            return;
        }

        if (fullName.Trim().Length > MaxFullNameLength)
        {
            result.AddError(
                nameof(EmployeeRequest.FullName),
                $"Full name must not exceed {MaxFullNameLength} characters.");
        }
    }

    private static void ValidateEmail(string? email, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            result.AddError(nameof(EmployeeRequest.Email), "Email is required.");
            return;
        }

        var trimmed = email.Trim();

        if (trimmed.Length > MaxEmailLength)
        {
            result.AddError(nameof(EmployeeRequest.Email), $"Email must not exceed {MaxEmailLength} characters.");
            return;
        }

        if (!IsValidEmail(trimmed))
        {
            result.AddError(nameof(EmployeeRequest.Email), "Email format is invalid.");
        }
    }

    private static void ValidateJobTitle(string? jobTitle, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(jobTitle))
        {
            result.AddError(nameof(EmployeeRequest.JobTitle), "Job title is required.");
            return;
        }

        if (jobTitle.Trim().Length > MaxJobTitleLength)
        {
            result.AddError(nameof(EmployeeRequest.JobTitle), $"Job title must not exceed {MaxJobTitleLength} characters.");
        }
    }

    private static void ValidateDepartment(string? department, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            result.AddError(nameof(EmployeeRequest.Department), "Department is required.");
            return;
        }

        if (department.Trim().Length > MaxDepartmentLength)
        {
            result.AddError(nameof(EmployeeRequest.Department), $"Department must not exceed {MaxDepartmentLength} characters.");
        }
    }

    private void ValidateHireDate(DateOnly hireDate, ValidationResult result)
    {
        if (hireDate == default)
        {
            result.AddError(nameof(EmployeeRequest.HireDate), "Hire date is required.");
            return;
        }

        // The server's local calendar date (via IClock) is the single definition of "today",
        // so the rule is deterministic in tests and consistent across requests.
        if (hireDate > _clock.Today)
        {
            result.AddError(nameof(EmployeeRequest.HireDate), "Hire date cannot be in the future.");
        }
    }

    private static void ValidateSalary(decimal salary, ValidationResult result)
    {
        if (salary <= 0m)
        {
            result.AddError(nameof(EmployeeRequest.BaseMonthlySalary), "Base monthly salary must be greater than zero.");
            return;
        }

        if (salary > MaxMonthlySalary)
        {
            result.AddError(
                nameof(EmployeeRequest.BaseMonthlySalary),
                $"Base monthly salary must not exceed {MaxMonthlySalary:N0}.");
        }

        if (decimal.Round(salary, 2) != salary)
        {
            result.AddError(
                nameof(EmployeeRequest.BaseMonthlySalary),
                "Base monthly salary must have at most two decimal places.");
        }
    }

    private static void ValidateStatus(EmployeeStatus status, ValidationResult result)
    {
        if (!Enum.IsDefined(status))
        {
            result.AddError(nameof(EmployeeRequest.Status), "Status must be Active or Inactive.");
        }
    }

    private static bool IsValidEmail(string email)
    {
        // MailAddress rejects the common bad cases without a regex, and requiring
        // Address == input rejects "Name <mail@example.com>" display strings.
        if (email.Any(char.IsWhiteSpace))
        {
            return false;
        }

        try
        {
            var address = new MailAddress(email);
            return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase)
                   && address.Host.Contains('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
