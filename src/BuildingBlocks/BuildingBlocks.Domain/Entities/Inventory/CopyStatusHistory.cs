namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class CopyStatusHistory : BaseTenantEntity
{
    public Guid BookCopyId { get; set; }
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ChangedBy { get; set; }
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;

    public BookCopy? BookCopy { get; set; }

    public CopyStatusHistory() : base() { }
    public CopyStatusHistory(Guid tenantId) : base(tenantId) { }
    public CopyStatusHistory(Guid id, Guid tenantId) : base(id, tenantId) { }
}
