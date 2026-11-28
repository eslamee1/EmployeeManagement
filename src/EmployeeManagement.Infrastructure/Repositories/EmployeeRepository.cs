using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private const int UniqueViolation = 2601;
    private const int DuplicateKey = 2627;

    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _context.Employees.FirstOrDefaultAsync(employee => employee.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? department,
        EmployeeStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // SQL Server's default case-insensitive collation makes this a case-insensitive LIKE.
            query = query.Where(employee => employee.FullName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(employee => employee.Department == department);
        }

        if (status.HasValue)
        {
            query = query.Where(employee => employee.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Skip/Take are translated to OFFSET/FETCH, so only the requested page leaves the database.
        var items = await query
            .OrderBy(employee => employee.FullName)
            .ThenBy(employee => employee.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<bool> ExistsByEmailAsync(
        string normalizedEmail,
        int? excludingId = null,
        CancellationToken cancellationToken = default)
        => _context.Employees.AnyAsync(
            employee => employee.Email == normalizedEmail &&
                        (excludingId == null || employee.Id != excludingId),
            cancellationToken);

    public Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
        => _context.Employees.AddAsync(employee, cancellationToken).AsTask();

    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _context.Employees.Update(employee);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _context.Employees.Remove(employee);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            // A concurrent request inserted the same email between our pre-check and the save.
            // The unique index is the real guard; translate it into a business error.
            var email = _context.ChangeTracker
                .Entries<Employee>()
                .Select(entry => entry.Entity.Email)
                .FirstOrDefault();

            throw new DuplicateEmailException(email ?? "the requested email");
        }
    }

    public async Task<IReadOnlyList<string>> GetDistinctDepartmentsAsync(CancellationToken cancellationToken = default)
        => await _context.Employees
            .AsNoTracking()
            .Select(employee => employee.Department)
            .Distinct()
            .OrderBy(department => department)
            .ToListAsync(cancellationToken);

    private static bool IsUniqueViolation(DbUpdateException exception)
        => exception.InnerException is SqlException { Number: UniqueViolation or DuplicateKey };
}
