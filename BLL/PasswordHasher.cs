using System;
using System.Security.Cryptography;

namespace CERP.BLL
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;

        public static void CreateHash(string password, out byte[] hash, out byte[] salt)
        {
            if (password == null) throw new ArgumentNullException("password");

            salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = derive.GetBytes(KeySize);
            }
        }

        public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null || storedHash == null || storedSalt == null) return false;
            if (storedHash.Length != KeySize || storedSalt.Length != SaltSize) return false;

            byte[] candidate;
            using (var derive = new Rfc2898DeriveBytes(password, storedSalt, Iterations, HashAlgorithmName.SHA256))
            {
                candidate = derive.GetBytes(KeySize);
            }

            int difference = 0;
            for (int i = 0; i < candidate.Length; i++)
            {
                difference |= candidate[i] ^ storedHash[i];
            }
            return difference == 0;
        }
    }
}
