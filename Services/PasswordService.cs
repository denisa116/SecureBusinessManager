using System.Security.Cryptography;

namespace SecureBusinessManager.Services
{
    public class PasswordService
    {
        public string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            using var algorithm = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);

            byte[] hash = algorithm.GetBytes(32);

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');

            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] savedHash = Convert.FromBase64String(parts[1]);

            using var algorithm = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);

            byte[] currentHash = algorithm.GetBytes(32);

            return CryptographicOperations.FixedTimeEquals(currentHash, savedHash);
        }
    }
}