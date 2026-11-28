namespace EmployeeManagement.Domain.Interfaces;

/// <summary>
/// Time abstraction so date rules (hire date, timestamps) stay deterministic in tests.
/// </summary>
public interface IClock
{
    DateOnly Today { get; }

    DateTime UtcNow { get; }
}
