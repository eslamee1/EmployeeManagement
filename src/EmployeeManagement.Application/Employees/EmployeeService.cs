using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Validators;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Employees;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly EmployeeValidator _validator;
    private readonly IClock _clock;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        IEmployeeRepository repository,
        EmployeeValidator validator,
        IClock clock,
        ILogger<EmployeeService> logger)
    {
        _repository = repository;
        _validator = validator;
        _clock = clock;
        _logger = logger;
    }

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(
        EmployeeQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidateQuery(query);

        var (items, totalCount) = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            NormalizeFilter(query.Search),
            NormalizeFilter(query.Department),
            query.Status,
            cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResult<EmployeeDto>(
            items.Select(Map).ToList(),
            totalCount,
            query.PageNumber,
            query.PageSize,
            totalPages);
    }

    public async Task<EmployeeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _repository.GetByIdAsync(id, cancellationToken);
        return Map(employee ?? throw new EmployeeNotFoundException(id));
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await EnsureEmailIsAvailableAsync(request.Email, excludingId: null, cancellationToken);

        var employee = new Employee(
            request.FullName.Trim(),
            EmployeeValidator.NormalizeEmail(request.Email),
            request.JobTitle.Trim(),
            request.Department.Trim(),
            request.HireDate,
            request.BaseMonthlySalary,
            request.Status,
            _clock.UtcNow);

        await _repository.AddAsync(employee, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Employee created with {EmployeeId}, email {Email} and department {Department}.",
            employee.Id,
            employee.Email,
            employee.Department);

        return Map(employee);
    }

    public async Task<EmployeeDto> UpdateAsync(
        int id,
        EmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var employee = await _repository.GetByIdAsync(id, cancellationToken)
                       ?? throw new EmployeeNotFoundException(id);

        Validate(request);
        await EnsureEmailIsAvailableAsync(request.Email, excludingId: id, cancellationToken);

        employee.Update(
            request.FullName.Trim(),
            EmployeeValidator.NormalizeEmail(request.Email),
            request.JobTitle.Trim(),
            request.Department.Trim(),
            request.HireDate,
            request.BaseMonthlySalary,
            request.Status,
            _clock.UtcNow);

        await _repository.UpdateAsync(employee, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Employee {EmployeeId} was updated.", id);

        return Map(employee);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _repository.GetByIdAsync(id, cancellationToken)
                       ?? throw new EmployeeNotFoundException(id);

        await _repository.DeleteAsync(employee, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Employee {EmployeeId} was deleted.", id);
    }

    public Task<IReadOnlyList<string>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
        => _repository.GetDistinctDepartmentsAsync(cancellationToken);

    private static void ValidateQuery(EmployeeQuery query)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (query.PageNumber < 1)
        {
            errors["pageNumber"] = new[] { "Page number must be 1 or greater." };
        }

        if (query.PageSize < 1 || query.PageSize > EmployeeQuery.MaxPageSize)
        {
            errors["pageSize"] = new[] { $"Page size must be between 1 and {EmployeeQuery.MaxPageSize}." };
        }

        if (query.Status.HasValue && !Enum.IsDefined(query.Status.Value))
        {
            errors["status"] = new[] { "Status must be Active or Inactive." };
        }

        if (query.Search?.Trim().Length > EmployeeValidator.MaxFullNameLength)
        {
            errors["search"] = new[] { $"Search must not exceed {EmployeeValidator.MaxFullNameLength} characters." };
        }

        if (query.Department?.Trim().Length > EmployeeValidator.MaxDepartmentLength)
        {
            errors["department"] = new[] { $"Department must not exceed {EmployeeValidator.MaxDepartmentLength} characters." };
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private void Validate(EmployeeRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }
    }

    private async Task EnsureEmailIsAvailableAsync(
        string email,
        int? excludingId,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = EmployeeValidator.NormalizeEmail(email);

        if (await _repository.ExistsByEmailAsync(normalizedEmail, excludingId, cancellationToken))
        {
            throw new DuplicateEmailException(normalizedEmail);
        }
    }

    private static string? NormalizeFilter(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static EmployeeDto Map(Employee employee) => new(
        employee.Id,
        employee.FullName,
        employee.Email,
        employee.JobTitle,
        employee.Department,
        employee.HireDate,
        employee.BaseMonthlySalary,
        employee.Status);
}
