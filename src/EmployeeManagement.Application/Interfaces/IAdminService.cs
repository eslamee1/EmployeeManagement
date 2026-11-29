using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Interfaces;

public interface IAdminService
{
    Task<IReadOnlyList<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserDetailDto> GetUserAsync(int id, CancellationToken cancellationToken = default);
    Task<UserDetailDto> CreateUserAsync(CreateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken = default);
    Task<UserDetailDto> UpdateUserAsync(int id, UpdateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PermissionDto>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserActivityLogDto>> GetActivityLogsAsync(int take, CancellationToken cancellationToken = default);
}
