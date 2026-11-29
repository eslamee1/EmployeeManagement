namespace EmployeeManagement.Domain.Entities;

public sealed class Role
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public bool IsSystem { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

    private Role()
    {
    }

    public Role(string name, string description, bool isSystem, DateTime utcNow)
    {
        Name = name;
        Description = description;
        IsSystem = isSystem;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public void Update(string name, string description, DateTime utcNow)
    {
        Name = name;
        Description = description;
        UpdatedAtUtc = utcNow;
    }
}