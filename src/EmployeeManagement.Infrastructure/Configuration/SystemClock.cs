using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.Infrastructure.Configuration;

public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    public DateTime UtcNow => DateTime.UtcNow;
}
