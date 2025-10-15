using FluentAssertions;
using OnlinePharmacyPortal.Services.Helpers;

namespace OnlinePharmacyPortal.Tests.Helpers
{
    public class PasswordHasherTests
    {
        [Fact]
        public void Hash_ShouldReturnNonEmptyString()
        {
            var password = "Test@123";
            var hash = PasswordHasher.Hash(password); // <--- Direct call

            hash.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void Verify_ShouldReturnTrueForCorrectPassword()
        {
            var password = "Test@123";
            var hash = PasswordHasher.Hash(password);

            PasswordHasher.Verify(password, hash).Should().BeTrue();
        }

        [Fact]
        public void Verify_ShouldReturnFalseForIncorrectPassword()
        {
            var password = "Test@123";
            var hash = PasswordHasher.Hash(password);

            PasswordHasher.Verify("WrongPassword", hash).Should().BeFalse();
        }
    }
}
