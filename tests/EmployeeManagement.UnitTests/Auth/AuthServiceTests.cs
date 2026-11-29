using EmployeeManagement.Application.Auth;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.UnitTests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EmployeeManagement.UnitTests.Auth;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task Valid_credentials_return_a_signed_token_response()
    {
        var service = CreateService(new FakeUserStore(HrUser()));

        var response = await service.LoginAsync(new LoginRequest("hr", "Demo.HR.2026!"));

        Assert.Equal("hr", response.Username);
        Assert.Contains("HR", response.Roles);
        Assert.Null(response.EmployeeId);
        Assert.Equal("Bearer", response.TokenType);
        Assert.Equal("signed-token", response.Token);
        Assert.Equal(new DateTimeOffset(FixedClock.DefaultUtcNow, TimeSpan.Zero).AddMinutes(60), response.ExpiresAt);
    }

    [Fact]
    public async Task Employee_role_keeps_the_employee_id_for_ownership_checks()
    {
        var service = CreateService(new FakeUserStore(EmployeeUser()));

        var response = await service.LoginAsync(new LoginRequest("emp", "Demo.Employee.2026!"));

        Assert.Contains("Employee", response.Roles);
        Assert.Equal(8, response.EmployeeId);
    }

    [Fact]
    public async Task Wrong_password_is_rejected_as_unauthorised()
    {
        var service = CreateService(new FakeUserStore(HrUser()));

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => service.LoginAsync(new LoginRequest("hr", "wrong")));
    }

    [Fact]
    public async Task Unknown_user_is_rejected_as_unauthorised()
    {
        var service = CreateService(new FakeUserStore(HrUser()));

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => service.LoginAsync(new LoginRequest("nobody", "Demo.HR.2026!")));
    }

    [Fact]
    public async Task Missing_credentials_are_reported_as_validation_errors()
    {
        var service = CreateService(new FakeUserStore(HrUser()));

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => service.LoginAsync(new LoginRequest(" ", " ")));

        Assert.True(exception.Errors.ContainsKey("username"));
        Assert.True(exception.Errors.ContainsKey("password"));
    }

    [Fact]
    public void Password_hasher_verifies_the_original_password_only()
    {
        var (hash, salt) = PasswordHasher.Hash("correct horse battery staple");

        Assert.True(PasswordHasher.Verify("correct horse battery staple", hash, salt));
        Assert.False(PasswordHasher.Verify("wrong password", hash, salt));
        Assert.NotEqual(hash, salt);
    }

    private static AuthService CreateService(IUserStore store) => new(
        store,
        new FakeTokenGenerator(),
        new AuthOptions { Key = new string('x', 32) },
        new FixedClock(new DateOnly(2026, 11, 15)),
        NullLogger<AuthService>.Instance);

    private static AppUser HrUser()
    {
        var (hash, salt) = PasswordHasher.Hash("Demo.HR.2026!");
        return new AppUser("hr", "HR", hash, salt, true, null, FixedClock.DefaultUtcNow);
    }

    private static AppUser EmployeeUser()
    {
        var (hash, salt) = PasswordHasher.Hash("Demo.Employee.2026!");
        return new AppUser("emp", "Employee", hash, salt, true, 8, FixedClock.DefaultUtcNow);
    }

    private sealed class FakeUserStore : IUserStore
    {
        private readonly AppUser _user;

        public FakeUserStore(AppUser user) => _user = user;

        public Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => Task.FromResult<AppUser?>(
                string.Equals(username.Trim(), _user.Username, StringComparison.OrdinalIgnoreCase)
                    ? _user
                    : null);

        public Task<AppUser?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<AppUser?>(_user.Id == id ? _user : null);

        public Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<string>>(_user.Username == "hr" ? new[] { "HR" } : new[] { "Employee" });

        public Task<IReadOnlyList<string>> GetPermissionsAsync(int userId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<string>>(_user.Username == "hr"
                ? new[] { "employees.read", "employees.write", "payroll.read", "users.read", "users.write", "roles.read", "activity.read" }
                : new[] { "payroll.read" });
    }

    private sealed class FakeTokenGenerator : ITokenGenerator
    {
        public string Generate(AppUser user, IEnumerable<string> roles, IEnumerable<string> permissions, AuthOptions options, DateTimeOffset expiresAt) => "signed-token";
    }
}
