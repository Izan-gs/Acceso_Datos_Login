using System;
using System.Security.Cryptography;

/// <summary>
/// Generates and verifies password hashes using PBKDF2.
/// </summary>
public class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100000;

    // Creates the password with its hash
    public void CreatePasswordHash(
        string password,
        out string passwordHash,
        out string passwordSalt
    )
    {
        byte[] salt = new byte[SaltSize];

        using (RandomNumberGenerator randomGenerator =
               RandomNumberGenerator.Create())
        {
            randomGenerator.GetBytes(salt);
        }

        byte[] hash = GenerateHash(password, salt);

        passwordSalt = Convert.ToBase64String(salt);
        passwordHash = Convert.ToBase64String(hash);
    }

    // Verifies Password
    public bool VerifyPassword(
        string password,
        string storedHash,
        string storedSalt
    )
    {
        bool isValid = false;

        try
        {
            byte[] salt = Convert.FromBase64String(storedSalt);
            byte[] originalHash = Convert.FromBase64String(storedHash);

            byte[] comparisonHash = GenerateHash(password, salt);

            isValid = FixedTimeEquals(originalHash, comparisonHash);
        }
        catch (FormatException)
        {
            isValid = false;
        }

        return isValid;
    }

    // Generates a Hash
    private byte[] GenerateHash(string password, byte[] salt)
    {
        using (Rfc2898DeriveBytes pbkdf2 =
               new Rfc2898DeriveBytes(
                   password,
                   salt,
                   Iterations,
                   HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(HashSize);
        }
    }

    // Compares both arrays without stopping at the first differing byte.
    private bool FixedTimeEquals(byte[] first, byte[] second)
    {
        bool isEqual = first.Length == second.Length;

        int difference = first.Length ^ second.Length;

        int maxLength = Math.Max(first.Length, second.Length);

        for (int i = 0; i < maxLength; i++)
        {
            byte firstByte = i < first.Length ? first[i] : (byte)0;
            byte secondByte = i < second.Length ? second[i] : (byte)0;

            difference |= firstByte ^ secondByte;
        }

        isEqual = difference == 0 && isEqual;

        return isEqual;
    }
}
