using LMS.BuildingBlocks.Domain.Exceptions;

namespace LMS.BuildingBlocks.Domain.Entities.Circulation;

public class Loan : BaseTenantEntity
{
    public Guid BookCopyId { get; set; }
    public Guid MemberId { get; set; }
    public Guid BranchId { get; set; }
    public DateTime LoanDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime DueDateUtc { get; set; }
    public DateTime? ReturnDateUtc { get; set; }
    public int RenewalCount { get; set; }
    public string Status { get; set; } = "Active"; // Active, Returned, Overdue, Lost, ClaimedReturned
    public string? IssuedBy { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    // Navigations
    public LMS.BuildingBlocks.Domain.Entities.Inventory.BookCopy? BookCopy { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Members.Member? Member { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Library.Branch? Branch { get; set; }
    public ICollection<LoanRenewal> Renewals { get; set; } = new List<LoanRenewal>();
    public ReturnInspection? ReturnInspection { get; set; }

    public Loan() : base() { }
    public Loan(Guid tenantId) : base(tenantId) { }
    public Loan(Guid id, Guid tenantId) : base(id, tenantId) { }

    /// <summary>
    /// Closes an active or overdue loan atomically while enforcing return invariants.
    /// </summary>
    public void MarkReturned(string receivedBy, DateTime? returnedAtUtc = null)
    {
        if (Status.Equals("Returned", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("Loan.AlreadyReturned", "This loan has already been returned.");
        }

        var returnTime = returnedAtUtc ?? DateTime.UtcNow;
        if (returnTime < LoanDateUtc)
        {
            throw new DomainException("Loan.InvalidReturnDate", "Return timestamp cannot precede the loan checkout timestamp.");
        }

        Status = "Returned";
        ReturnDateUtc = returnTime;
        ReceivedBy = receivedBy;
    }

    /// <summary>
    /// Extends the loan due date if the loan is active and respects renewal policies.
    /// </summary>
    public void ExtendDueDate(DateTime newDueDateUtc, int maxRenewals)
    {
        if (!Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("Loan.RenewalNotAllowed", $"Only active loans can be renewed (current status: '{Status}').");
        }

        if (RenewalCount >= maxRenewals)
        {
            throw new DomainException("Loan.MaxRenewalsReached", $"Maximum renewal limit ({maxRenewals}) has been reached.");
        }

        DueDateUtc = newDueDateUtc;
        RenewalCount++;
    }
}
