using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Interfaces;

/// <summary>
/// Persistence abstraction for the Employee aggregate. Implemented with EF Core in Infrastructure
/// and with an in-memory fake in unit tests.
/// </summary>
public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? department,
        EmployeeStatus? status,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string normalizedEmail, int? excludingId = null, CancellationToken cancellationToken = default);

    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);

    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task DeleteAsync(Employee employee, CancellationToken cancellationToken = default);

    /// <summary>Persists pending changes. Implementations translate unique-constraint violations.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetDistinctDepartmentsAsync(CancellationToken cancellationToken = default);
}
