using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs;

public sealed record EmployeeDto(
    int Id,
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status);

/// <summary>Payload for both create and update: the editable fields are identical.</summary>
public sealed record EmployeeRequest(
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
