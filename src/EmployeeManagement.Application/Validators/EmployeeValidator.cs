using System.Net.Mail;
using System.Text.RegularExpressions;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Application.Validators;

public sealed class EmployeeValidator
{
    public const int MaxFullNameLength = 100;
    public const int MinFullNameLength = 3;
    public const int MaxJobTitleLength = 100;
    public const int MinJobTitleLength = 2;
    public const int MaxDepartmentLength = 100;
    public const int MinDepartmentLength = 2;
    public const int MaxEmailLength = 254;
    public const decimal MaxMonthlySalary = 1_000_000_000m;

    private static readonly Regex FullNamePattern = new(
        @"^[\p{L}][\p{L}'\-]*(?: [\p{L}][\p{L}'\-]*)+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex JobTitlePattern = new(
        @"^[\p{L}\p{N}&.,/+\-][\p{L}\p{N}&.,/+\- ]*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex DepartmentPattern = new(
        @"^[\p{L}][\p{L}&'\- ]*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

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

        var trimmed = fullName.Trim();

        if (trimmed.Length < MinFullNameLength)
        {
            result.AddError(
                nameof(EmployeeRequest.FullName),
                $"Full name must contain at least {MinFullNameLength} characters.");
        }
        else if (trimmed.Length > MaxFullNameLength)
        {
            result.AddError(
                nameof(EmployeeRequest.FullName),
                $"Full name must not exceed {MaxFullNameLength} characters.");
        }

        if (!FullNamePattern.IsMatch(trimmed))
        {
            result.AddError(
                nameof(EmployeeRequest.FullName),
                "Full name must contain at least two words of letters, separated by a single space.");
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

        var trimmed = jobTitle.Trim();

        if (trimmed.Length < MinJobTitleLength)
        {
            result.AddError(
                nameof(EmployeeRequest.JobTitle),
                $"Job title must contain at least {MinJobTitleLength} characters.");
        }
        else if (trimmed.Length > MaxJobTitleLength)
        {
            result.AddError(
                nameof(EmployeeRequest.JobTitle),
                $"Job title must not exceed {MaxJobTitleLength} characters.");
        }

        if (!JobTitlePattern.IsMatch(trimmed))
        {
            result.AddError(
                nameof(EmployeeRequest.JobTitle),
                "Job title contains unsupported characters.");
        }
    }

    private static void ValidateDepartment(string? department, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            result.AddError(nameof(EmployeeRequest.Department), "Department is required.");
            return;
        }

        var trimmed = department.Trim();

        if (trimmed.Length < MinDepartmentLength)
        {
            result.AddError(
                nameof(EmployeeRequest.Department),
                $"Department must contain at least {MinDepartmentLength} characters.");
        }
        else if (trimmed.Length > MaxDepartmentLength)
        {
            result.AddError(
                nameof(EmployeeRequest.Department),
                $"Department must not exceed {MaxDepartmentLength} characters.");
        }

        if (!DepartmentPattern.IsMatch(trimmed))
        {
            result.AddError(
                nameof(EmployeeRequest.Department),
                "Department contains unsupported characters.");
        }
    }

    private void ValidateHireDate(DateOnly hireDate, ValidationResult result)
    {
        if (hireDate == default)
        {
            result.AddError(nameof(EmployeeRequest.HireDate), "Hire date is required.");
            return;
        }

        if (hireDate > _clock.Today)
        {
            result.AddError(nameof(EmployeeRequest.HireDate), "Hire date cannot be in the future.");
        }

        if (hireDate < new DateOnly(1900, 1, 1))
        {
            result.AddError(nameof(EmployeeRequest.HireDate), "Hire date cannot be before 1900-01-01.");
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
        if (email.Any(char.IsWhiteSpace) || email.Contains("..", StringComparison.Ordinal))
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
