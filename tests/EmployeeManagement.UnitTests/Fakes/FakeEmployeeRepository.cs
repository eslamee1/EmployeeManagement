using System.Reflection;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.UnitTests.Fakes;

/// <summary>
/// In-memory repository used by unit tests. It mimics the query semantics of the EF Core
/// implementation (filtering, ordering, paging) without touching a database.
/// </summary>
internal sealed class FakeEmployeeRepository : IEmployeeRepository
{
    private static readonly PropertyInfo IdProperty =
        typeof(Employee).GetProperty(nameof(Employee.Id))!;

    private readonly List<Employee> _employees = new();
    private int _nextId = 1;

    public IReadOnlyList<Employee> Items => _employees;

    public FakeEmployeeRepository Seed(params Employee[] employees)
    {
        foreach (var employee in employees)
        {
            EnsureId(employee);
            _employees.Add(employee);
        }

        return this;
    }

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_employees.FirstOrDefault(employee => employee.Id == id));

    public Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? department,
        EmployeeStatus? status,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Employee> query = _employees;

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(employee =>
                employee.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(employee => employee.Department == department);
        }

        if (status.HasValue)
        {
            query = query.Where(employee => employee.Status == status.Value);
        }

        var ordered = query.OrderBy(employee => employee.FullName).ThenBy(employee => employee.Id).ToList();
        var page = ordered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult<(IReadOnlyList<Employee>, int)>((page, ordered.Count));
    }

    public Task<bool> ExistsByEmailAsync(
        string normalizedEmail,
        int? excludingId = null,
        CancellationToken cancellationToken = default)
        => Task.FromResult(_employees.Any(employee =>
            employee.Email == normalizedEmail &&
            (excludingId == null || employee.Id != excludingId)));

    public Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        EnsureId(employee);
        _employees.Add(employee);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task DeleteAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _employees.RemoveAll(candidate => candidate.Id == employee.Id);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<IReadOnlyList<string>> GetDistinctDepartmentsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>(_employees
            .Select(employee => employee.Department)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(department => department)
            .ToList());

    private void EnsureId(Employee employee)
    {
        if (employee.Id == 0)
        {
            AssignId(employee);
            return;
        }

        _nextId = Math.Max(_nextId, employee.Id + 1);
    }

    private void AssignId(Employee employee)
        => IdProperty.SetValue(employee, _nextId++);
}
