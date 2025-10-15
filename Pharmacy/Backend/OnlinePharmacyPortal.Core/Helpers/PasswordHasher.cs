using System.Security.Cryptography;
using System.Text;

namespace OnlinePharmacyPortal.Services.Helpers
{
    public static class PasswordHasher
    {
        /// <summary>
        /// Hashes a plain-text password using SHA256
        /// </summary>
        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty", nameof(password));

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// Verifies if a plain-text password matches a hashed password
        /// </summary>
        public static bool Verify(string password, string hashedPassword)
        {
            var hashOfInput = Hash(password);
            return hashOfInput == hashedPassword;
        }
    }
}
