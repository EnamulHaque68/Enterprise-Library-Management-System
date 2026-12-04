using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.UnitTests.Auth;

public class PasswordSecurityTests
{
    private readonly PasswordHasherService _hasher;

    public PasswordSecurityTests()
    {
        var options = Options.Create(new PasswordPolicyOptions
        {
            RequiredLength = 8,
            RequireDigit = true,
            RequireLowercase = true,
            RequireUppercase = true,
            RequireNonAlphanumeric = true
        });

        _hasher = new PasswordHasherService(options);
    }

    [Fact]
    public void HashPassword_ShouldProduceDifferentHash_ForSamePassword()
    {
        const string password = "SecurePassword123!";

        var hash1 = _hasher.HashPassword(password);
        var hash2 = _hasher.HashPassword(password);

        hash1.Should().NotBeNullOrWhiteSpace();
        hash2.Should().NotBeNullOrWhiteSpace();
        hash1.Should().NotBe(hash2); // PBKDF2 with unique salts
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_ForCorrectPassword()
    {
        const string password = "MySecretPassword123!";
        var hash = _hasher.HashPassword(password);

        var isValid = _hasher.VerifyPassword(password, hash);

        isValid.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_ForIncorrectPassword()
    {
        const string password = "MySecretPassword123!";
        var hash = _hasher.HashPassword(password);

        var isValid = _hasher.VerifyPassword("WrongPassword!", hash);

        isValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("Short1!")] // < 8 chars
    [InlineData("alllowercase1!")] // No uppercase
    [InlineData("ALLUPPERCASE1!")] // No lowercase
    [InlineData("NoSpecialChars12")] // No special char
    [InlineData("NoDigitsInPassword!")] // No digit
    public void ValidatePasswordPolicy_ShouldReject_WeakPasswords(string weakPassword)
    {
        var isValid = _hasher.ValidatePasswordPolicy(weakPassword, out var errors);

        isValid.Should().BeFalse();
        errors.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("ValidP@ssw0rd!")]
    [InlineData("Enterprise2026#Secure")]
    [InlineData("Strong_Lib_Mgt$99")]
    public void ValidatePasswordPolicy_ShouldAccept_StrongPasswords(string strongPassword)
    {
        var isValid = _hasher.ValidatePasswordPolicy(strongPassword, out var errors);

        isValid.Should().BeTrue();
        errors.Should().BeEmpty();
    }
}
