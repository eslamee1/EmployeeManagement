namespace EmployeeManagement.Domain.Entities;

public sealed class Permission
{
    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Module { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

    private Permission()
    {
    }

    public Permission(string code, string name, string description, string module, DateTime utcNow)
    {
        Code = code;
        Name = name;
        Description = description;
        Module = module;
        CreatedAtUtc = utcNow;
    }
}