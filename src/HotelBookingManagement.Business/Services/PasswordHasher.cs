using System.Security.Cryptography;
using System.Text;

namespace HotelBookingManagement.Business.Services;

internal static class PasswordHasher
{
    internal const int Iterations = 600000;
    internal static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    internal static bool Verify(string password, string stored, out bool legacy)
    {
        legacy = false;
        if (stored == null) return false;
        try
        {
            if (stored.Length == 64 && !stored.Contains('$'))
            {
                byte[] expected = Convert.FromHexString(stored);
                byte[] actual = SHA256.HashData(Encoding.UTF8.GetBytes(password));
                legacy = CryptographicOperations.FixedTimeEquals(expected, actual);
                return legacy;
            }
            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out int iterations) || iterations < 10000 || iterations > 2000000) return false;
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);
            if (salt.Length != 16 || expectedHash.Length != 32) return false;
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
        catch (FormatException) { return false; }
    }
}
