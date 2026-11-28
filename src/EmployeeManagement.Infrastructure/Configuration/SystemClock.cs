using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Configuration;

/// <summary>
/// The server's local calendar date defines "today" for the hire-date rule. Using one clock
/// everywhere keeps the rule consistent and lets tests freeze time.
/// </summary>
public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    public DateTime UtcNow => DateTime.UtcNow;
}
