using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IUserStore _userStore;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly AuthOptions _options;
    private readonly IClock _clock;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserStore userStore,
        ITokenGenerator tokenGenerator,
        AuthOptions options,
        IClock clock,
        ILogger<AuthService> logger)
    {
        _userStore = userStore;
        _tokenGenerator = tokenGenerator;
        _options = options;
        _clock = clock;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Trim().Length > 100)
        {
            errors["username"] = new[] { "Username is required and must not exceed 100 characters." };
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length > 100)
        {
            errors["password"] = new[] { "Password is required and must not exceed 100 characters." };
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var username = request.Username.Trim();
        var user = await _userStore.FindByUsernameAsync(username, cancellationToken);

        if (user is null || !user.IsActive || !PasswordHasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            _logger.LogWarning("Login failed for {Username}.", username);
            throw new UnauthorizedException("The username or password is incorrect.");
        }

        var roles = await _userStore.GetRolesAsync(user.Id, cancellationToken);
        var permissions = await _userStore.GetPermissionsAsync(user.Id, cancellationToken);
        var expiresAt = new DateTimeOffset(_clock.UtcNow, TimeSpan.Zero)
            .AddMinutes(_options.ExpiryMinutes);

        var token = _tokenGenerator.Generate(user, roles, permissions, _options, expiresAt);

        _logger.LogInformation(
            "Login succeeded for {Username} with roles {Roles} and employee {EmployeeId}.",
            user.Username,
            roles,
            user.EmployeeId);

        return new LoginResponse(
            token,
            "Bearer",
            expiresAt,
            user.Id,
            user.Username,
            user.DisplayName,
            roles,
            permissions,
            user.EmployeeId);
    }
}
