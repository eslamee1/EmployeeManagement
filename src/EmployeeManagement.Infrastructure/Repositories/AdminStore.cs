using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class AdminStore : IAdminStore
{
    private readonly AppDbContext _context;
    public AdminStore(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<AppUser>> GetUsersAsync(CancellationToken cancellationToken = default) =>
        await _context.AppUsers.AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .OrderBy(u => u.Username).ToListAsync(cancellationToken);

    public async Task<AppUser?> GetUserAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.AppUsers.AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role!)
                .ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<AppUser?> GetUserForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.AppUsers.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<bool> UsernameExistsAsync(string username, int? excludeUserId, CancellationToken cancellationToken = default) =>
        await _context.AppUsers.AnyAsync(u => u.Username.ToLower() == username.ToLower() && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public async Task<bool> EmployeeExistsAsync(int employeeId, CancellationToken cancellationToken = default) =>
        await _context.Employees.AnyAsync(e => e.Id == employeeId, cancellationToken);

    public async Task<bool> EmployeeLinkedToOtherUserAsync(int employeeId, int? excludeUserId, CancellationToken cancellationToken = default) =>
        await _context.AppUsers.AnyAsync(u => u.EmployeeId == employeeId && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public async Task<IReadOnlyList<Role>> GetRolesByIdsAsync(IReadOnlyList<int> roleIds, CancellationToken cancellationToken = default) =>
        await _context.Roles.Where(r => roleIds.Contains(r.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken cancellationToken = default) =>
        await _context.Roles.AsNoTracking().Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).OrderBy(r => r.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Permission>> GetPermissionsAsync(CancellationToken cancellationToken = default) =>
        await _context.Permissions.AsNoTracking().OrderBy(p => p.Module).ThenBy(p => p.Code).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserActivityLog>> GetActivityLogsAsync(int take, CancellationToken cancellationToken = default) =>
        await _context.UserActivityLogs.AsNoTracking().OrderByDescending(l => l.CreatedAtUtc).Take(take).ToListAsync(cancellationToken);

    public async Task AddUserAsync(AppUser user, IReadOnlyList<Role> roles, CancellationToken cancellationToken = default)
    {
        await _context.AppUsers.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        foreach (var role in roles) _context.UserRoles.Add(new UserRole(user.Id, role.Id));
    }

    public Task ReplaceUserRolesAsync(AppUser user, IReadOnlyList<Role> roles, CancellationToken cancellationToken = default)
    {
        _context.UserRoles.RemoveRange(_context.UserRoles.Where(ur => ur.UserId == user.Id));
        foreach (var role in roles) _context.UserRoles.Add(new UserRole(user.Id, role.Id));
        return Task.CompletedTask;
    }

    public async Task AddActivityAsync(UserActivityLog log, CancellationToken cancellationToken = default) =>
        await _context.UserActivityLogs.AddAsync(log, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
}
