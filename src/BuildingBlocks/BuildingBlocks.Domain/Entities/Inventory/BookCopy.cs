using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Exceptions;

namespace LMS.BuildingBlocks.Domain.Entities.Inventory;

public class BookCopy : BaseTenantEntity
{
    public Guid BookId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? LocationId { get; set; }
    public string AccessionNumber { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Status { get; set; } = "Available"; // Available, Issued, Reserved, UnderRepair, Maintenance, Lost, Damaged, Withdrawn, InTransit
    public string Condition { get; set; } = "Good"; // New, Good, Fair, Poor, Damaged
    public decimal Price { get; set; }
    public DateTime AcquisitionDate { get; set; } = DateTime.UtcNow;
    public string? AcquisitionSource { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[]? RowVersion { get; set; }

    // Navigation properties
    public Book? Book { get; set; }
    public Branch? Branch { get; set; }
    public Location? Location { get; set; }
    public ICollection<CopyStatusHistory> StatusHistories { get; set; } = new List<CopyStatusHistory>();
    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public BookCopy() : base() { }
    public BookCopy(Guid tenantId) : base(tenantId) { }
    public BookCopy(Guid id, Guid tenantId) : base(id, tenantId) { }

    /// <summary>
    /// Ensures a physical copy can be loaned out normally.
    /// </summary>
    public void MarkIssued()
    {
        if (!IsActive)
        {
            throw new DomainException("BookCopy.Inactive", "Inactive copy cannot be issued.");
        }

        if (!Status.Equals("Available", StringComparison.OrdinalIgnoreCase) &&
            !Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("BookCopy.NotAvailable", $"Physical copy in '{Status}' status cannot be issued.");
        }

        Status = "Issued";
    }

    public void TransitionStatus(string nextStatus)
    {
        if (string.IsNullOrWhiteSpace(nextStatus))
        {
            throw new DomainException("BookCopy.InvalidStatus", "Target copy status cannot be empty.");
        }

        Status = nextStatus;
    }
}
