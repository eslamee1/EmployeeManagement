using System.Security.Cryptography;

namespace EmployeeManagement.Application.Auth;

public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int KeySize = 32;
    private const int SaltSize = 16;

    public static (string Hash, string Salt) Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Derive(password, salt);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public static bool Verify(string password, string expectedHash, string expectedSalt)
    {
        try
        {
            var salt = Convert.FromBase64String(expectedSalt);
            var actual = Derive(password, salt);
            var expected = Convert.FromBase64String(expectedHash);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Derive(string password, byte[] salt)
        => Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
}
