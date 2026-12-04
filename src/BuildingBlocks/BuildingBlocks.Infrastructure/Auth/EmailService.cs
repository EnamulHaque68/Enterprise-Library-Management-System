using LMS.BuildingBlocks.Contracts.Auth;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Auth;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Email dispatched to recipient {ToEmail}. Subject: {Subject}. Delivery simulated.", toEmail, subject);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string resetToken, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Password reset token generated for recipient {ToEmail}. Delivery simulated in current environment.", toEmail);
        return Task.CompletedTask;
    }

    public Task SendEmailVerificationAsync(string toEmail, string verificationToken, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Email verification token generated for recipient {ToEmail}. Delivery simulated in current environment.", toEmail);
        return Task.CompletedTask;
    }

    public Task SendAccountLockedAlertAsync(string toEmail, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("Account lockout security notification generated for {ToEmail}.", toEmail);
        return Task.CompletedTask;
    }
}
