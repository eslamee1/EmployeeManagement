using EmployeeManagement.Application.Auth;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace EmployeeManagement.Infrastructure.Auth;

public sealed class ConfiguredUserStore : IUserStore
{
    private readonly IReadOnlyDictionary<string, AppUser> _users;

    public ConfiguredUserStore(IConfiguration configuration)
    {
        var settings = configuration.GetSection(AuthOptions.SectionName).Get<UserSettings>()
                       ?? new UserSettings();

        if (settings.Users.Count == 0)
        {
            throw new InvalidOperationException(
                "Auth:Users must contain at least one account. Set Auth__Users__0__Username and the matching fields.");
        }

        var users = new Dictionary<string, AppUser>(StringComparer.OrdinalIgnoreCase);

        foreach (var setting in settings.Users)
        {
            if (string.IsNullOrWhiteSpace(setting.Username) || string.IsNullOrWhiteSpace(setting.Password))
            {
                throw new InvalidOperationException("Every Auth:Users entry needs a username and a password.");
            }

            if (setting.Role == UserRole.Employee && setting.EmployeeId is null or <= 0)
            {
                throw new InvalidOperationException(
                    $"The employee account '{setting.Username}' needs a positive EmployeeId.");
            }

            var (hash, salt) = PasswordHasher.Hash(setting.Password);

            users.Add(
                setting.Username.Trim(),
                new AppUser(setting.Username.Trim(), hash, salt, setting.Role, setting.EmployeeId));
        }

        _users = users;
    }

    public Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        _users.TryGetValue(username.Trim(), out var user);
        return Task.FromResult(user);
    }

    private sealed class UserSettings
    {
        public List<UserSetting> Users { get; set; } = new();
    }

    private sealed class UserSetting
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public int? EmployeeId { get; set; }
    }
}
