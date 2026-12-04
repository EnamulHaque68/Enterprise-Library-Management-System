namespace LMS.BuildingBlocks.Contracts.Members;

public class MembershipRenewalDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid MembershipTypeId { get; set; }
    public string MembershipTypeName { get; set; } = string.Empty;
    public DateTime PreviousExpiryDate { get; set; }
    public DateTime NewExpiryDate { get; set; }
    public DateTime RenewalDate { get; set; }
    public decimal FeePaid { get; set; }
    public string? PaymentReference { get; set; }
    public string? ProcessedBy { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class RenewMembershipRequest
{
    public Guid? MembershipTypeId { get; set; } // Optional new membership type
    public int? ExtensionMonths { get; set; } // Optional override, defaults to type's duration
    public decimal FeePaid { get; set; } = 0.00m;
    public string? PaymentReference { get; set; }
    public string? Notes { get; set; }
}

public class MemberStatusHistoryDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
    public string? ChangedBy { get; set; }
}
