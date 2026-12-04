using LMS.BuildingBlocks.Domain.Entities.Library;

namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class StocktakeSession : BaseTenantEntity
{
    public Guid BranchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public string Status { get; set; } = "InProgress"; // InProgress, Completed, Cancelled
    public string? ConductedBy { get; set; }
    public string? Notes { get; set; }

    public Branch? Branch { get; set; }
    public ICollection<StocktakeItem> Items { get; set; } = new List<StocktakeItem>();

    public StocktakeSession() : base() { }
    public StocktakeSession(Guid tenantId) : base(tenantId) { }
    public StocktakeSession(Guid id, Guid tenantId) : base(id, tenantId) { }
}
