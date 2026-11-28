using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities;

public sealed record AppUser(
    string Username,
    string PasswordHash,
    string PasswordSalt,
    UserRole Role,
    int? EmployeeId);
