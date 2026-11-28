namespace EmployeeManagement.Domain.Interfaces;

public interface IClock
{
    DateOnly Today { get; }

    DateTime UtcNow { get; }
}
