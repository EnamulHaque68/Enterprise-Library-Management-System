namespace LMS.BuildingBlocks.Contracts.Auth;

public record LoginRequest(
    string UsernameOrEmail,
    string Password,
    Guid? TenantId = null);

public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? Username = null,
    string? PhoneNumber = null,
    string? Address = null,
    Guid? TenantId = null);

public record RefreshTokenRequest(
    string RefreshToken);

public record RevokeTokenRequest(
    string? RefreshToken = null);

public record ForgotPasswordRequest(
    string Email,
    Guid? TenantId = null);

public record ResetPasswordRequest(
    string Email,
    string Token,
    string NewPassword);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword);

public record VerifyEmailRequest(
    string Email,
    string Token);

public record ResendVerificationRequest(
    string Email,
    Guid? TenantId = null);

public record UserDto(
    Guid Id,
    Guid? TenantId,
    Guid? BranchId,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions);

public record AuthResponse(
    bool Succeeded,
    string? AccessToken,
    string? RefreshToken,
    DateTime? ExpiresAtUtc,
    UserDto? User = null,
    string? Message = null);
