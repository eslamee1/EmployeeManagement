using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Interfaces;

public interface IAdminStore
{
    Task<IReadOnlyList<AppUser>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<AppUser?> GetUserAsync(int id, CancellationToken cancellationToken = default);
    Task<AppUser?> GetUserForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, int? excludeUserId, CancellationToken cancellationToken = default);
    Task<bool> EmployeeExistsAsync(int employeeId, CancellationToken cancellationToken = default);
    Task<bool> EmployeeLinkedToOtherUserAsync(int employeeId, int? excludeUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetRolesByIdsAsync(IReadOnlyList<int> roleIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Permission>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserActivityLog>> GetActivityLogsAsync(int take, CancellationToken cancellationToken = default);
    Task AddUserAsync(AppUser user, IReadOnlyList<Role> roles, CancellationToken cancellationToken = default);
    Task ReplaceUserRolesAsync(AppUser user, IReadOnlyList<Role> roles, CancellationToken cancellationToken = default);
    Task AddActivityAsync(UserActivityLog log, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
