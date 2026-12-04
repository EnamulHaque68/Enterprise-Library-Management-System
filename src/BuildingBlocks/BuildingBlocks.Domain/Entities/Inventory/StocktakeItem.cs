using LMS.BuildingBlocks.Domain.Entities.Library;

namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class StocktakeItem : BaseTenantEntity
{
    public Guid StocktakeSessionId { get; set; }
    public Guid BookCopyId { get; set; }
    public DateTime ScannedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ScannedBy { get; set; }
    public Guid? ExpectedLocationId { get; set; }
    public Guid? FoundLocationId { get; set; }
    public string DiscrepancyStatus { get; set; } = "Matched"; // Matched, Misplaced, Missing, Unexpected
    public string? Notes { get; set; }

    public StocktakeSession? StocktakeSession { get; set; }
    public BookCopy? BookCopy { get; set; }
    public Location? ExpectedLocation { get; set; }
    public Location? FoundLocation { get; set; }

    public StocktakeItem() : base() { }
    public StocktakeItem(Guid tenantId) : base(tenantId) { }
    public StocktakeItem(Guid id, Guid tenantId) : base(id, tenantId) { }
}
