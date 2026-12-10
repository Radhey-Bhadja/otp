using System;
using System.Security.Cryptography;
using System.Text;

namespace OtpSmsModule.Security
{
    /// <summary>
    /// Cryptographic helpers for OTP generation/hashing and PBKDF2 password hashing.
    /// </summary>
    public static class CryptoHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int PasswordIterations = 100000;

        /// <summary>
        /// Generates a cryptographically secure 6-digit numeric OTP (000000 - 999999).
        /// </summary>
        public static string GenerateNumericOtp(int digits = 6)
        {
            if (digits < 4 || digits > 8)
                throw new ArgumentOutOfRangeException("digits", "OTP length must be between 4 and 8.");

            int maxExclusive = 1;
            for (int i = 0; i < digits; i++)
                maxExclusive *= 10;

            byte[] buffer = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
            {
                // Rejection sampling avoids modulo bias.
                uint maxValid = (uint.MaxValue / (uint)maxExclusive) * (uint)maxExclusive;
                uint value;
                do
                {
                    rng.GetBytes(buffer);
                    value = BitConverter.ToUInt32(buffer, 0);
                } while (value >= maxValid);

                int code = (int)(value % (uint)maxExclusive);
                return code.ToString("D" + digits);
            }
        }

        public static string GenerateRandomSaltHex(int byteLength = 16)
        {
            byte[] bytes = new byte[byteLength];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return BytesToHex(bytes);
        }

        public static string HashOtp(string otp, string saltHex)
        {
            using (var sha = SHA256.Create())
            {
                byte[] input = Encoding.UTF8.GetBytes(saltHex + ":" + (otp ?? string.Empty).Trim());
                byte[] hash = sha.ComputeHash(input);
                return BytesToHex(hash);
            }
        }

        public static bool VerifyOtpHash(string otp, string saltHex, string expectedHashHex)
        {
            if (string.IsNullOrEmpty(otp) || string.IsNullOrEmpty(saltHex) || string.IsNullOrEmpty(expectedHashHex))
                return false;

            string actualHashHex = HashOtp(otp, saltHex);
            return FixedTimeEquals(actualHashHex, expectedHashHex);
        }

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.", "password");

            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, PasswordIterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                return PasswordIterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            string[] parts = storedHash.Split('.');
            if (parts.Length != 3)
                return false;

            int iterations;
            if (!int.TryParse(parts[0], out iterations) || iterations < 10000)
                return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expectedHash = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                return FixedTimeEquals(actualHash, expectedHash);
            }
        }

        private static bool FixedTimeEquals(string a, string b)
        {
            return FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];

            return diff == 0;
        }

        private static string BytesToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
                sb.Append(bytes[i].ToString("x2"));
            return sb.ToString();
        }
    }
}
