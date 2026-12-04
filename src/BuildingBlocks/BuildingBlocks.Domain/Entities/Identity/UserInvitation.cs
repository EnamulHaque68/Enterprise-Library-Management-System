namespace LMS.BuildingBlocks.Domain.Entities.Identity;

public class UserInvitation : BaseEntity
{
    public Guid? TenantId { get; set; }
    public Guid? BranchId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmail { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? InvitedByUserId { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;
    public bool IsValid => !IsAccepted && !IsRevoked && !IsExpired;

    public UserInvitation() : base() { }
    public UserInvitation(Guid id) : base(id) { }
}
