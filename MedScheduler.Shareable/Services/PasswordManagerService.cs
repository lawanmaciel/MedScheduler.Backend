using System.Collections;
using System.Security.Cryptography;
using System.Text;
using MedScheduler.Shareable.Contracts;

namespace MedScheduler.Application.Services;

public sealed class PasswordManagerService : IPasswordManager
{
    public string EncryptPassword(string password)
    {
        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] saltedPassword = new byte[passwordBytes.Length + salt.Length];
        Buffer.BlockCopy(passwordBytes, 0, saltedPassword, 0, passwordBytes.Length);
        Buffer.BlockCopy(salt, 0, saltedPassword, passwordBytes.Length, salt.Length);

        using (var sha256 = SHA256.Create())
        {
            byte[] hashedPassword = sha256.ComputeHash(saltedPassword);
            return $"{Convert.ToBase64String(hashedPassword)}:{Convert.ToBase64String(salt)}";
        }
    }

    public bool DecryptPassword(string hashedPassword, string enteredPassword)
    {
        string[] parts = hashedPassword.Split(':');
        byte[] storedHash = Convert.FromBase64String(parts[0]);
        byte[] salt = Convert.FromBase64String(parts[1]);

        byte[] enteredPasswordBytes = Encoding.UTF8.GetBytes(enteredPassword);
        byte[] saltedEnteredPassword = new byte[enteredPasswordBytes.Length + salt.Length];
        Buffer.BlockCopy(enteredPasswordBytes, 0, saltedEnteredPassword, 0, enteredPasswordBytes.Length);
        Buffer.BlockCopy(salt, 0, saltedEnteredPassword, enteredPasswordBytes.Length, salt.Length);

        using (var sha256 = SHA256.Create())
        {
            byte[] computedHash = sha256.ComputeHash(saltedEnteredPassword);
            return StructuralComparisons.StructuralEqualityComparer.Equals(storedHash, computedHash);
        }
    }
}