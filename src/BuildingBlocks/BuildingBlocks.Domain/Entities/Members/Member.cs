namespace LMS.BuildingBlocks.Domain.Entities.Members;

public class Member : BaseTenantEntity
{
    public Guid? UserId { get; set; }
    public Guid? InstitutionId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid MembershipTypeId { get; set; }
    public string MembershipNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string MemberCategory { get; set; } = "Student"; // Student, Faculty, Staff, Public, Corporate, Other
    public string Status { get; set; } = "Active"; // Active, Inactive, Suspended, Expired, Blacklisted
    public DateTime MembershipStartDate { get; set; } = DateTime.UtcNow;
    public DateTime MembershipExpiryDate { get; set; }
    public int TotalActiveLoans { get; set; }
    public int OverdueLoansCount { get; set; }
    public decimal OutstandingFineBalance { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    public LMS.BuildingBlocks.Domain.Entities.Library.Institution? Institution { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Library.Branch? Branch { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Identity.User? User { get; set; }
    public LMS.BuildingBlocks.Domain.Entities.Membership.MembershipType? MembershipType { get; set; }
    public ICollection<LibraryCard> LibraryCards { get; set; } = new List<LibraryCard>();
    public ICollection<MemberStatusHistory> StatusHistories { get; set; } = new List<MemberStatusHistory>();
    public ICollection<MembershipRenewal> Renewals { get; set; } = new List<MembershipRenewal>();

    public Member() : base() { }
    public Member(Guid tenantId) : base(tenantId) { }
    public Member(Guid id, Guid tenantId) : base(id, tenantId) { }
}
