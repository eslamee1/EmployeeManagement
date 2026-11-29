using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Interfaces;

public interface IUserStore
{
    Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);

    Task<AppUser?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetPermissionsAsync(int userId, CancellationToken cancellationToken = default);
}
