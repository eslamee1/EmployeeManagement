namespace EmployeeManagement.Domain.Entities;

public sealed class Page
{
    public int Id { get; private set; }

    public int ModuleId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Route { get; private set; } = string.Empty;

    public Module? Module { get; private set; }

    private Page()
    {
    }

    public Page(int moduleId, string code, string name, string route)
    {
        ModuleId = moduleId;
        Code = code;
        Name = name;
        Route = route;
    }
}