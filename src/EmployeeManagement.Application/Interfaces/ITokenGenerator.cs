using EmployeeManagement.Application.Auth;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface ITokenGenerator
{
    string Generate(AppUser user, IEnumerable<string> roles, IEnumerable<string> permissions, AuthOptions options, DateTimeOffset expiresAt);
}
