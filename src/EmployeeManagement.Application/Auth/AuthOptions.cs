namespace EmployeeManagement.Application.Auth;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "EmployeeManagement.Api";

    public string Audience { get; set; } = "EmployeeManagement.Client";

    public int ExpiryMinutes { get; set; } = 60;

    public void Validate()
    {
        if (Key.Length < 32)
        {
            throw new InvalidOperationException(
                "Auth:Key must contain at least 32 characters. Set Auth__Key from a secret store.");
        }

        if (ExpiryMinutes is < 1 or > 1440)
        {
            throw new InvalidOperationException("Auth:ExpiryMinutes must be between 1 and 1440.");
        }
    }
}
