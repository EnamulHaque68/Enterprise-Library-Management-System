namespace LMS.BuildingBlocks.Contracts.Users;

public class UserInvitationDto
{
    public Guid Id { get; set; }
    public Guid? TenantId { get; set; }
    public Guid? BranchId { get; set; }
    public string Email { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? InvitedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool IsValid { get; set; }
}

public class CreateInvitationRequest
{
    public string Email { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public Guid? BranchId { get; set; }
}

public class AcceptInvitationRequest
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}
