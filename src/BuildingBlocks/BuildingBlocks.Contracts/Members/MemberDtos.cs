namespace LMS.BuildingBlocks.Contracts.Members;

public class MemberDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public Guid MembershipTypeId { get; set; }
    public string MembershipTypeName { get; set; } = string.Empty;
    public string MembershipTypeCode { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string MemberCategory { get; set; } = "Student";
    public string Status { get; set; } = "Active";
    public DateTime MembershipStartDate { get; set; }
    public DateTime MembershipExpiryDate { get; set; }
    public int TotalActiveLoans { get; set; }
    public int OverdueLoansCount { get; set; }
    public decimal OutstandingFineBalance { get; set; }
    public string? Notes { get; set; }
    public bool HasPortalAccess => UserId.HasValue;
    public string? PrimaryCardBarcode { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class MemberDetailDto : MemberDto
{
    public string? UserEmail { get; set; }
    public string? UserUsername { get; set; }
    public IReadOnlyList<LibraryCardDto> LibraryCards { get; set; } = new List<LibraryCardDto>();
    public IReadOnlyList<MemberStatusHistoryDto> StatusHistories { get; set; } = new List<MemberStatusHistoryDto>();
    public IReadOnlyList<MembershipRenewalDto> Renewals { get; set; } = new List<MembershipRenewalDto>();
}

public class MemberFilterRequest
{
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public string? MemberCategory { get; set; }
    public Guid? MembershipTypeId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? InstitutionId { get; set; }
    public bool? IsExpired { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class CreateMemberRequest
{
    public Guid? InstitutionId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid MembershipTypeId { get; set; }
    public string? MembershipNumber { get; set; } // Auto-generated if omitted
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string MemberCategory { get; set; } = "Student";
    public DateTime? MembershipStartDate { get; set; }
    public string? Notes { get; set; }
    public string? InitialCardBarcode { get; set; } // Optional card issuance on creation
    public Guid? LinkToUserId { get; set; } // Optional portal account link
}

public class UpdateMemberRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string MemberCategory { get; set; } = "Student";
    public Guid MembershipTypeId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Notes { get; set; }
}

public class ChangeMemberStatusRequest
{
    public string NewStatus { get; set; } = string.Empty; // Active, Inactive, Suspended, Expired, Blacklisted
    public string Reason { get; set; } = string.Empty;
}

public class LinkUserAccountRequest
{
    public Guid UserId { get; set; }
}

public class MemberEligibilityDto
{
    public Guid MemberId { get; set; }
    public string MembershipNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public bool IsEligible { get; set; }
    public int MaxAllowedLoans { get; set; }
    public int CurrentActiveLoans { get; set; }
    public int OverdueLoansCount { get; set; }
    public decimal OutstandingFineBalance { get; set; }
    public decimal MaxFineThreshold { get; set; }
    public DateTime MembershipExpiryDate { get; set; }
    public bool IsExpired { get; set; }
    public List<string> IneligibilityReasons { get; set; } = new();
}
