using FluentAssertions;
using OnlinePharmacyPortal.Core.Helpers;

namespace OnlinePharmacyPortal.Tests.Helpers
{
    public class ValidatorTests
    {
        [Theory]
        [InlineData("test@example.com")]
        [InlineData("user.name@domain.co")]
        public void IsValidEmail_ShouldReturnTrue_ForValidEmails(string email)
        {
            Validator.IsValidEmail(email).Should().BeTrue();
        }

        [Theory]
        [InlineData("invalid-email")]
        [InlineData("user@com")]
        [InlineData("")]
        [InlineData(null)]
        public void IsValidEmail_ShouldReturnFalse_ForInvalidEmails(string email)
        {
            Validator.IsValidEmail(email).Should().BeFalse();
        }

        [Theory]
        [InlineData("9876543210")]
        [InlineData("1234567890")]
        public void IsValidPhone_ShouldReturnTrue_ForValidPhones(string phone)
        {
            Validator.IsValidPhone(phone).Should().BeTrue();
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("phone123")]
        [InlineData("")]
        [InlineData(null)]
        public void IsValidPhone_ShouldReturnFalse_ForInvalidPhones(string phone)
        {
            Validator.IsValidPhone(phone).Should().BeFalse();
        }

        [Theory]
        [InlineData("Hello")]
        [InlineData("123")]
        public void IsNotEmpty_ShouldReturnTrue_ForNonEmptyStrings(string input)
        {
            Validator.IsNotEmpty(input).Should().BeTrue();
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void IsNotEmpty_ShouldReturnFalse_ForEmptyStrings(string input)
        {
            Validator.IsNotEmpty(input).Should().BeFalse();
        }
    }
}
