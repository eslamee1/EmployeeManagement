using EmployeeManagement.Application.Auth;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface ITokenGenerator
{
    string Generate(AppUser user, AuthOptions options, DateTimeOffset expiresAt);
}
