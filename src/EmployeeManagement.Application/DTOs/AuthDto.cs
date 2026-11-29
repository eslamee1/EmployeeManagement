namespace EmployeeManagement.Application.DTOs;

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(
    string Token,
    string TokenType,
    DateTimeOffset ExpiresAt,
    int UserId,
    string Username,
    string DisplayName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    int? EmployeeId);
