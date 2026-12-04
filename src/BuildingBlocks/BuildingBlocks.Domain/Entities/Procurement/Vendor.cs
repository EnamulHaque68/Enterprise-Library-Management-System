namespace LMS.BuildingBlocks.Domain.Entities.Procurement;

public class Vendor : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public string? TaxId { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }

    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public Vendor() : base() { }
    public Vendor(Guid tenantId) : base(tenantId) { }
    public Vendor(Guid id, Guid tenantId) : base(id, tenantId) { }
}
