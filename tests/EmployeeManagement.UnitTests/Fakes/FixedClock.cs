using EmployeeManagement.Domain.Interfaces;

namespace EmployeeManagement.UnitTests.Fakes;

/// <summary>Freezes time so date-dependent rules are deterministic.</summary>
internal sealed class FixedClock : IClock
{
    public static readonly DateTime DefaultUtcNow = new(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc);

    public FixedClock(DateOnly? today = null, DateTime? utcNow = null)
    {
        UtcNow = utcNow ?? DefaultUtcNow;
        Today = today ?? DateOnly.FromDateTime(UtcNow);
    }

    public DateOnly Today { get; }

    public DateTime UtcNow { get; }
}
