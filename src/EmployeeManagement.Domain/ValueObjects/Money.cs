namespace EmployeeManagement.Domain.ValueObjects;

/// <summary>
/// Single source of truth for monetary rounding.
/// Money is always <see cref="decimal"/>; displayed components are rounded to two decimal places
/// using <see cref="MidpointRounding.AwayFromZero"/> (the common commercial convention).
/// </summary>
public static class Money
{
    public const int Scale = 2;

    public static decimal Round(decimal value) => Math.Round(value, Scale, MidpointRounding.AwayFromZero);
}
