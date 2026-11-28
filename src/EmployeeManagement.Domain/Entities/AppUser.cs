using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities;

public sealed class AppUser
{
    public int Id { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string PasswordSalt { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public int? EmployeeId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    private AppUser()
    {
    }

    public AppUser(
        string username,
        string passwordHash,
        string passwordSalt,
        UserRole role,
        int? employeeId,
        DateTime utcNow)
    {
        Username = username;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Role = role;
        EmployeeId = employeeId;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }
}
