namespace EmployeeManagement.Domain.Entities;

public sealed class RolePermission
{
    public int RoleId { get; private set; }

    public int PermissionId { get; private set; }

    public Role? Role { get; private set; }

    public Permission? Permission { get; private set; }

    private RolePermission()
    {
    }

    public RolePermission(int roleId, int permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }
}