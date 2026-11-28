using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Validators;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Application.Employees;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly EmployeeValidator _validator;
    private readonly IClock _clock;

    public EmployeeService(IEmployeeRepository repository, EmployeeValidator validator, IClock clock)
    {
        _repository = repository;
        _validator = validator;
        _clock = clock;
    }

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(
        EmployeeQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(query.PageNumber, query.PageSize, query.Status);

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

        return Map(employee);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _repository.GetByIdAsync(id, cancellationToken)
                       ?? throw new EmployeeNotFoundException(id);

        await _repository.DeleteAsync(employee, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public Task<IReadOnlyList<string>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
        => _repository.GetDistinctDepartmentsAsync(cancellationToken);

    private static void ValidatePagination(int pageNumber, int pageSize, EmployeeStatus? status)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (pageNumber < 1)
        {
            errors["pageNumber"] = new[] { "Page number must be 1 or greater." };
        }

        if (pageSize < 1 || pageSize > EmployeeQuery.MaxPageSize)
        {
            errors["pageSize"] = new[] { $"Page size must be between 1 and {EmployeeQuery.MaxPageSize}." };
        }

        if (status.HasValue && !Enum.IsDefined(status.Value))
        {
            errors["status"] = new[] { "Status must be Active or Inactive." };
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
