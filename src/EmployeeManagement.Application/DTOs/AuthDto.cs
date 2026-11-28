namespace EmployeeManagement.Application.DTOs;

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(
    string Token,
    string TokenType,
    DateTimeOffset ExpiresAt,
    string Username,
    string Role,
    int? EmployeeId);
