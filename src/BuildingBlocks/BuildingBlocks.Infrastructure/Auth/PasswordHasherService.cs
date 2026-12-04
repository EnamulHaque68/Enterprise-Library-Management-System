using System.Text.RegularExpressions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace LMS.BuildingBlocks.Infrastructure.Auth;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<User> _hasher = new();
    private readonly PasswordPolicyOptions _policy;

    public PasswordHasherService(IOptions<PasswordPolicyOptions> policyOptions)
    {
        _policy = policyOptions.Value;
    }

    public string HashPassword(string password)
    {
        var dummyUser = new User();
        return _hasher.HashPassword(dummyUser, password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        var dummyUser = new User();
        var result = _hasher.VerifyHashedPassword(dummyUser, passwordHash, password);
        return result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
    }

    public bool ValidatePasswordPolicy(string password, out List<string> errors)
    {
        errors = new List<string>();

        if (string.IsNullOrEmpty(password) || password.Length < _policy.RequiredLength)
        {
            errors.Add($"Password must be at least {_policy.RequiredLength} characters long.");
        }

        if (_policy.RequireDigit && !password.Any(char.IsDigit))
        {
            errors.Add("Password must contain at least one numerical digit ('0'-'9').");
        }

        if (_policy.RequireLowercase && !password.Any(char.IsLower))
        {
            errors.Add("Password must contain at least one lowercase letter ('a'-'z').");
        }

        if (_policy.RequireUppercase && !password.Any(char.IsUpper))
        {
            errors.Add("Password must contain at least one uppercase letter ('A'-'Z').");
        }

        if (_policy.RequireNonAlphanumeric && !password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            errors.Add("Password must contain at least one special character.");
        }

        return errors.Count == 0;
    }
}
