using System.Security.Cryptography;
using System.Text;

namespace AutomaticDtr.Services;

internal static class Passwords
{
    private const int Iterations = 600_000;
    private const string Header = "pbkdf2-sha256$600000$";

    public static string Create(string password)
    {
        var normalized = password.Normalize();
        bool upper = false, lower = false, digit = false, special = false;
        foreach (var character in normalized.EnumerateRunes())
        {
            upper |= Rune.IsUpper(character);
            lower |= Rune.IsLower(character);
            digit |= Rune.IsDigit(character);
            special |= Rune.IsPunctuation(character) || Rune.IsSymbol(character);
        }
        if (!(upper && lower && digit && special))
            throw new ArgumentException("Include an uppercase letter, a lowercase letter, a number and a special character.");
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Derive(normalized, salt);
        try { return Header + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(key); }
        finally { CryptographicOperations.ZeroMemory(key); }
    }

    public static bool Matches(string password, string? stored)
    {
        var salt = new byte[16];
        var expected = new byte[32];
        var valid = false;
        if (stored != null && stored.StartsWith(Header, StringComparison.Ordinal))
        {
            var parts = stored[Header.Length..].Split('$');
            valid = parts.Length == 2 &&
                Convert.TryFromBase64String(parts[0], salt, out int saltLength) && saltLength == salt.Length &&
                Convert.TryFromBase64String(parts[1], expected, out int keyLength) && keyLength == expected.Length;
        }
        // Do the same costly operation for unknown accounts and malformed records.
        var actual = Derive(password.Normalize(), salt);
        try { return CryptographicOperations.FixedTimeEquals(actual, expected) && valid; }
        finally
        {
            CryptographicOperations.ZeroMemory(expected);
            CryptographicOperations.ZeroMemory(actual);
        }
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
}
