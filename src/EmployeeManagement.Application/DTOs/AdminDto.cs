namespace EmployeeManagement.Application.DTOs;

public sealed record PermissionDto(int Id, string Code, string Name, string Description, string Module);

public sealed record RoleDto(int Id, string Name, string Description, bool IsSystem, IReadOnlyList<PermissionDto> Permissions);

public sealed record UserListItemDto(
    int Id,
    string Username,
    string DisplayName,
    bool IsActive,
    int? EmployeeId,
    IReadOnlyList<string> Roles,
    DateTime CreatedAtUtc);

public sealed record UserDetailDto(
    int Id,
    string Username,
    string DisplayName,
    bool IsActive,
    int? EmployeeId,
    IReadOnlyList<RoleDto> Roles,
    IReadOnlyList<string> Permissions,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record CreateUserRequest(
    string Username,
    string DisplayName,
    string Password,
    bool IsActive,
    int? EmployeeId,
    IReadOnlyList<int> RoleIds);

public sealed record UpdateUserRequest(
    string Username,
    string DisplayName,
    bool IsActive,
    int? EmployeeId,
    IReadOnlyList<int> RoleIds,
    string? NewPassword);

public sealed record UserActivityLogDto(
    int Id,
    int? UserId,
    string Username,
    string Action,
    string EntityType,
    string EntityId,
    string Details,
    DateTime CreatedAtUtc);
