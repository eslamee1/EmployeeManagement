using EmployeeManagement.Application.Auth;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Application.Admin;

public sealed class AdminService : IAdminService
{
    private readonly IAdminStore _store;
    private readonly IClock _clock;

    public AdminService(IAdminStore store, IClock clock)
    {
        _store = store;
        _clock = clock;
    }

    public async Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _store.GetUsersAsync(cancellationToken);
        return users.Select(u => new UserListItemDto(
            u.Id, u.Username, u.DisplayName, u.IsActive, u.EmployeeId,
            u.UserRoles.Select(ur => ur.Role!.Name).OrderBy(x => x).ToList(),
            u.CreatedAtUtc)).ToList();
    }

    public async Task<UserDetailDto> GetUserAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _store.GetUserAsync(id, cancellationToken) ?? throw new NotFoundException("User", id);
        return MapDetail(user);
    }

    public async Task<UserDetailDto> CreateUserAsync(CreateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken = default)
    {
        ValidateUser(request.Username, request.DisplayName, request.RoleIds, request.Password, true);
        var username = request.Username.Trim();
        if (await _store.UsernameExistsAsync(username, null, cancellationToken))
            throw new ConflictException($"Username '{username}' already exists.", new Dictionary<string, string[]> { ["username"] = ["Username must be unique."] });

        await ValidateEmployeeId(request.EmployeeId, null, cancellationToken);
        var roles = await LoadRoles(request.RoleIds, cancellationToken);
        var now = _clock.UtcNow;
        var (hash, salt) = PasswordHasher.Hash(request.Password);
        var user = new AppUser(username, request.DisplayName.Trim(), hash, salt, request.IsActive, request.EmployeeId, now);
        await _store.AddUserAsync(user, roles, cancellationToken);
        await _store.AddActivityAsync(new UserActivityLog(actorUserId, actorUsername, "create", "User", user.Id.ToString(), $"Created user {user.Username}", now), cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return (await GetUserAsync(user.Id, cancellationToken));
    }

    public async Task<UserDetailDto> UpdateUserAsync(int id, UpdateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken = default)
    {
        ValidateUser(request.Username, request.DisplayName, request.RoleIds, request.NewPassword, false);
        var user = await _store.GetUserForUpdateAsync(id, cancellationToken) ?? throw new NotFoundException("User", id);
        var username = request.Username.Trim();
        if (await _store.UsernameExistsAsync(username, id, cancellationToken))
            throw new ConflictException($"Username '{username}' already exists.", new Dictionary<string, string[]> { ["username"] = ["Username must be unique."] });

        await ValidateEmployeeId(request.EmployeeId, id, cancellationToken);
        var roles = await LoadRoles(request.RoleIds, cancellationToken);
        var now = _clock.UtcNow;
        user.Update(username, request.DisplayName.Trim(), request.IsActive, request.EmployeeId, now);
        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            var (hash, salt) = PasswordHasher.Hash(request.NewPassword);
            user.SetPassword(hash, salt, now);
        }
        await _store.ReplaceUserRolesAsync(user, roles, cancellationToken);
        await _store.AddActivityAsync(new UserActivityLog(actorUserId, actorUsername, "update", "User", user.Id.ToString(), $"Updated user {user.Username}", now), cancellationToken);
        await _store.SaveChangesAsync(cancellationToken);
        return await GetUserAsync(user.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _store.GetRolesAsync(cancellationToken);
        return roles.Select(r => new RoleDto(r.Id, r.Name, r.Description, r.IsSystem,
            r.RolePermissions.Select(rp => rp.Permission!).Select(p => new PermissionDto(p.Id, p.Code, p.Name, p.Description, p.Module)).OrderBy(p => p.Code).ToList())).ToList();
    }

    public async Task<IReadOnlyList<PermissionDto>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        var perms = await _store.GetPermissionsAsync(cancellationToken);
        return perms.Select(p => new PermissionDto(p.Id, p.Code, p.Name, p.Description, p.Module)).ToList();
    }

    public async Task<IReadOnlyList<UserActivityLogDto>> GetActivityLogsAsync(int take, CancellationToken cancellationToken = default)
    {
        take = Math.Clamp(take <= 0 ? 100 : take, 1, 500);
        var logs = await _store.GetActivityLogsAsync(take, cancellationToken);
        return logs.Select(l => new UserActivityLogDto(l.Id, l.UserId, l.Username, l.Action, l.EntityType, l.EntityId, l.Details, l.CreatedAtUtc)).ToList();
    }

    private static UserDetailDto MapDetail(AppUser user)
    {
        var roles = user.UserRoles.Select(ur => ur.Role!).OrderBy(r => r.Name)
            .Select(r => new RoleDto(r.Id, r.Name, r.Description, r.IsSystem,
                r.RolePermissions.Select(rp => rp.Permission!).Select(p => new PermissionDto(p.Id, p.Code, p.Name, p.Description, p.Module)).OrderBy(p => p.Code).ToList()))
            .ToList();
        var permissions = roles.SelectMany(r => r.Permissions).Select(p => p.Code).Distinct().OrderBy(x => x).ToList();
        return new UserDetailDto(user.Id, user.Username, user.DisplayName, user.IsActive, user.EmployeeId, roles, permissions, user.CreatedAtUtc, user.UpdatedAtUtc);
    }

    private static void ValidateUser(string username, string displayName, IReadOnlyList<int> roleIds, string? password, bool passwordRequired)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 3 || username.Trim().Length > 100)
            errors["username"] = ["Username is required and must be between 3 and 100 characters."];
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length < 3 || displayName.Trim().Length > 150)
            errors["displayName"] = ["Display name is required and must be between 3 and 150 characters."];
        if (roleIds is null || roleIds.Count == 0)
            errors["roleIds"] = ["At least one role is required."];
        if (passwordRequired && (string.IsNullOrWhiteSpace(password) || password.Length < 8))
            errors["password"] = ["Password is required and must be at least 8 characters."];
        if (!passwordRequired && !string.IsNullOrWhiteSpace(password) && password.Length < 8)
            errors["newPassword"] = ["New password must be at least 8 characters."];
        if (errors.Count > 0) throw new ValidationException(errors);
    }

    private async Task<List<Role>> LoadRoles(IReadOnlyList<int> roleIds, CancellationToken ct)
    {
        var roles = await _store.GetRolesByIdsAsync(roleIds.Distinct().ToList(), ct);
        if (roles.Count != roleIds.Distinct().Count())
            throw new ValidationException(new Dictionary<string, string[]> { ["roleIds"] = ["One or more roles are invalid."] });
        return roles.ToList();
    }

    private async Task ValidateEmployeeId(int? employeeId, int? currentUserId, CancellationToken ct)
    {
        if (employeeId is null) return;
        if (!await _store.EmployeeExistsAsync(employeeId.Value, ct))
            throw new ValidationException(new Dictionary<string, string[]> { ["employeeId"] = ["Employee does not exist."] });
        if (await _store.EmployeeLinkedToOtherUserAsync(employeeId.Value, currentUserId, ct))
            throw new ConflictException("Employee is already linked to another user.", new Dictionary<string, string[]> { ["employeeId"] = ["Employee is already linked to another user."] });
    }
}
