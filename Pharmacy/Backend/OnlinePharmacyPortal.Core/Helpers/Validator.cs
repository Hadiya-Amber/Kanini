using System.Text.RegularExpressions;

namespace OnlinePharmacyPortal.Core.Helpers
{
    public static class Validator
    {
        /// <summary>
        /// Validates if a string is a valid email address
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Simple email regex
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validates if a string is a valid phone number (10 digits)
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var regex = new Regex(@"^\d{10}$");
            return regex.IsMatch(phone);
        }

        /// <summary>
        /// Validates if input string is not null, empty, or whitespace
        /// </summary>
        public static bool IsNotEmpty(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }
    }
}
