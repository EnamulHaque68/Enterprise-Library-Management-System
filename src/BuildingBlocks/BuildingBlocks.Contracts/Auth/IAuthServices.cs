using System.Security.Claims;

namespace LMS.BuildingBlocks.Contracts.Auth;

public interface IPasswordHasherService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
    bool ValidatePasswordPolicy(string password, out List<string> errors);
}

public interface ITokenService
{
    string GenerateAccessToken(
        Guid userId, 
        string username, 
        string email, 
        Guid? tenantId, 
        Guid? branchId, 
        Guid? institutionId, 
        IEnumerable<string> roles, 
        IEnumerable<string> permissions);

    string GenerateRefreshTokenString();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
    Task SendPasswordResetEmailAsync(string toEmail, string resetToken, CancellationToken cancellationToken = default);
    Task SendEmailVerificationAsync(string toEmail, string verificationToken, CancellationToken cancellationToken = default);
    Task SendAccountLockedAlertAsync(string toEmail, CancellationToken cancellationToken = default);
}
