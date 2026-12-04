namespace LMS.BuildingBlocks.Contracts.Members;

public class LibraryCardDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = "Active";
    public bool IsPrimary { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class IssueLibraryCardRequest
{
    public Guid MemberId { get; set; }
    public string? CardNumber { get; set; } // Auto-generated if omitted
    public string? Barcode { get; set; } // Auto-generated if omitted
    public DateTime? ExpiryDate { get; set; } // Defaults to member's expiry date
    public bool IsPrimary { get; set; } = true;
    public string? Notes { get; set; }
}

public class UpdateLibraryCardStatusRequest
{
    public string Status { get; set; } = "Active"; // Active, Lost, Stolen, Expired, Deactivated
    public string? Notes { get; set; }
}
