using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.Reservations;

namespace LMS.BuildingBlocks.Contracts.Members;

public class MemberDashboardDto
{
    public Guid MemberId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string MembershipNumber { get; set; } = string.Empty;
    public string MembershipTypeName { get; set; } = string.Empty;
    public string MembershipStatus { get; set; } = "Active";
    public DateTime MembershipExpiryDate { get; set; }
    public int DaysUntilExpiry { get; set; }
    public bool IsMembershipExpired { get; set; }
    public string? BranchName { get; set; }
    public string? PrimaryCardBarcode { get; set; }
    public int ActiveLoansCount { get; set; }
    public int OverdueLoansCount { get; set; }
    public int ActiveReservationsCount { get; set; }
    public int ReadyForPickupReservationsCount { get; set; }
    public decimal OutstandingFineBalance { get; set; }
    public int UnreadNotificationsCount { get; set; }
    public IReadOnlyList<LoanDto> RecentLoans { get; set; } = new List<LoanDto>();
    public IReadOnlyList<ReservationDto> ActiveReservations { get; set; } = new List<ReservationDto>();
}

public class MemberProfileDto
{
    public Guid MemberId { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string MemberCategory { get; set; } = "Student";
    public string MembershipNumber { get; set; } = string.Empty;
    public string MembershipTypeName { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? InstitutionName { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime MembershipStartDate { get; set; }
    public DateTime MembershipExpiryDate { get; set; }
    public string? PrimaryCardBarcode { get; set; }
    public IReadOnlyList<LibraryCardDto> Cards { get; set; } = new List<LibraryCardDto>();
}

public class UpdateMyProfileRequest
{
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}

public class MemberMembershipInfoDto
{
    public string MembershipNumber { get; set; } = string.Empty;
    public string MembershipTypeName { get; set; } = string.Empty;
    public string MembershipTypeCode { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime StartDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysRemaining { get; set; }
    public bool IsExpired { get; set; }
    public int MaxAllowedLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public int MaxRenewalsAllowed { get; set; }
    public int GracePeriodDays { get; set; }
    public decimal DailyFineAmount { get; set; }
    public bool CanRenewOnline { get; set; }
    public IReadOnlyList<MembershipRenewalDto> RenewalHistory { get; set; } = new List<MembershipRenewalDto>();
    public IReadOnlyList<MemberStatusHistoryDto> StatusHistory { get; set; } = new List<MemberStatusHistoryDto>();
}

public class CreateMyReservationRequest
{
    public Guid BookId { get; set; }
    public Guid? PickupBranchId { get; set; }
    public string? Notes { get; set; }
}

public class CancelMyReservationRequest
{
    public string? Reason { get; set; }
}
