namespace EmployeeManagement.Domain.Entities;

public sealed class AppUser
{
    public int Id { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string PasswordSalt { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public int? EmployeeId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    private AppUser()
    {
    }

    public AppUser(
        string username,
        string displayName,
        string passwordHash,
        string passwordSalt,
        bool isActive,
        int? employeeId,
        DateTime utcNow)
    {
        Username = username;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        IsActive = isActive;
        EmployeeId = employeeId;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public void Update(string username, string displayName, bool isActive, int? employeeId, DateTime utcNow)
    {
        Username = username;
        DisplayName = displayName;
        IsActive = isActive;
        EmployeeId = employeeId;
        UpdatedAtUtc = utcNow;
    }

    public void SetPassword(string passwordHash, string passwordSalt, DateTime utcNow)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        UpdatedAtUtc = utcNow;
    }
}