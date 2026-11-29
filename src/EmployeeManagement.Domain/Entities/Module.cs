namespace EmployeeManagement.Domain.Entities;

public sealed class Module
{
    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public ICollection<Page> Pages { get; private set; } = new List<Page>();

    private Module()
    {
    }

    public Module(string code, string name, string description)
    {
        Code = code;
        Name = name;
        Description = description;
    }
}