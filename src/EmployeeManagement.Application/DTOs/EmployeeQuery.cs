using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs;

public sealed class EmployeeQuery
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>Case-insensitive partial match on the employee's full name.</summary>
    public string? Search { get; set; }

    /// <summary>Exact department match.</summary>
    public string? Department { get; set; }

    public EmployeeStatus? Status { get; set; }
}
