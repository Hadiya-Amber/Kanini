using System.Security.Cryptography;
using System.Text;

namespace Restuarant_Management.Utils
{
    public static class PasswordHasher
    {
        // Hash the password (for registration)
        public static string Hash(string password)
        {
            using var sha256 = SHA256.Create();  //Creates an instance of the SHA256 hashing algorithm.
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password)); //Converts the password string into a byte array
            return Convert.ToBase64String(bytes);  //Converts the hash bytes into a Base64 string
        }

        // Verify stored hash against entered password
        public static bool Verify(string password, string storedHash)
        {
            var hashOfInput = Hash(password);
            return hashOfInput == storedHash;
        }
    }
}


//using System.Security.Cryptography;
//using System.Text;

//namespace Restuarant_Management.Utils
//{
//    public static class PasswordHasher
//    {
//        public static string Hash(string password)
//        {
//            using var sha256 = SHA256.Create();
//            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
//            return Convert.ToBase64String(bytes);
//        }

//        public static bool Verify(string password, string storedHash)
//        {
//            var hashOfInput = Hash(password);
//            return hashOfInput == storedHash;
//        }
//    }
//}

