using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Auth;

public sealed class DbUserStore : IUserStore
{
    private readonly AppDbContext _context;

    public DbUserStore(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim().ToLower();
        return await _context.AppUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username.ToLower() == normalizedUsername, cancellationToken);
    }
}