namespace LMS.BuildingBlocks.Domain.Entities.Members;

public class LibraryCard : BaseTenantEntity
{
    public Guid MemberId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = "Active"; // Active, Lost, Stolen, Expired, Deactivated
    public bool IsPrimary { get; set; } = true;
    public string? Notes { get; set; }

    public Member? Member { get; set; }

    public LibraryCard() : base() { }
    public LibraryCard(Guid tenantId) : base(tenantId) { }
    public LibraryCard(Guid id, Guid tenantId) : base(id, tenantId) { }
}
