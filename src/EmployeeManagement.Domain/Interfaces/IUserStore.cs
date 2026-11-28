using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Interfaces;

public interface IUserStore
{
    Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
