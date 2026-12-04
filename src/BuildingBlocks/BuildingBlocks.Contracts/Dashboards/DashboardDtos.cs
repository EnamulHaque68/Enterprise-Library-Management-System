namespace LMS.BuildingBlocks.Contracts.Dashboards;

public class PlatformAdminDashboardDto
{
    public int TotalTenants { get; set; }
    public int ActiveTenants { get; set; }
    public int SuspendedTenants { get; set; }
    public int TotalInstitutions { get; set; }
    public int TotalLibraries { get; set; }
    public int TotalBranches { get; set; }
    public int TotalPlatformUsers { get; set; }
    public int TotalGlobalBooks { get; set; }
    public int TotalGlobalCopies { get; set; }
    public SystemHealthSummaryDto SystemHealth { get; set; } = new();
    public List<TenantSummaryMetricDto> RecentTenants { get; set; } = new();
}

public class SystemHealthSummaryDto
{
    public string OverallStatus { get; set; } = "Operational"; // Operational, Degraded, Critical
    public bool DatabaseHealthy { get; set; } = true;
    public bool BackgroundWorkersHealthy { get; set; } = true;
    public bool FileStorageHealthy { get; set; } = true;
    public double DatabaseLatencyMs { get; set; }
    public DateTime LastCheckedUtc { get; set; } = DateTime.UtcNow;
}

public class TenantSummaryMetricDto
{
    public Guid TenantId { get; set; }
    public string Identifier { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int UsersCount { get; set; }
    public int BooksCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class InstitutionAdminDashboardDto
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;

    // Catalog & Inventory
    public int TotalCatalogTitles { get; set; }
    public int TotalPhysicalCopies { get; set; }
    public int TotalAvailableCopies { get; set; }
    public int TotalBorrowedCopies { get; set; }
    public int TotalReservedCopies { get; set; }
    public int TotalLostOrDamagedCopies { get; set; }

    // Members
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ExpiredMembers { get; set; }

    // Circulation Today & Totals
    public int IssuesToday { get; set; }
    public int ReturnsToday { get; set; }
    public int RenewalsToday { get; set; }
    public int TotalActiveLoans { get; set; }
    public int TotalOverdueLoans { get; set; }
    public double OverdueRatePercentage { get; set; }

    // Reservations
    public int TotalPendingReservations { get; set; }
    public int TotalHoldsReadyForPickup { get; set; }

    // Financial
    public decimal TotalOutstandingFines { get; set; }
    public decimal TotalCollectedFines { get; set; }
    public decimal TotalWaivedFines { get; set; }

    // Digital Library
    public int TotalDigitalResources { get; set; }
    public int TotalDigitalAccessEvents { get; set; }

    // Branch Breakdowns
    public List<BranchOperationalSummaryDto> BranchSummaries { get; set; } = new();
}

public class BranchOperationalSummaryDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public int ReadyHolds { get; set; }
    public int RegisteredStaffCount { get; set; }
}

public class LibrarianDashboardDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;

    // Desk Daily Metrics
    public int IssuesToday { get; set; }
    public int ReturnsToday { get; set; }
    public int RenewalsToday { get; set; }
    public int TotalBranchCopies { get; set; }
    public int AvailableBranchCopies { get; set; }

    // Hold Shelf & Overdues
    public int ReadyHoldsCount { get; set; }
    public int PendingHoldsCount { get; set; }
    public int OverdueLoansCount { get; set; }

    // Action Items / Urgent Desk Alerts
    public List<OverdueAlertDto> TopOverdueAlerts { get; set; } = new();
    public List<ReadyHoldDeskItemDto> ReadyHoldShelfItems { get; set; } = new();
    public List<UpcomingDeskEventDto> UpcomingEvents { get; set; } = new();
}

public class OverdueAlertDto
{
    public Guid LoanId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberNumber { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime DueDateUtc { get; set; }
    public int DaysOverdue { get; set; }
    public decimal CurrentFine { get; set; }
}

public class ReadyHoldDeskItemDto
{
    public Guid ReservationId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberNumber { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime HoldReadySinceUtc { get; set; }
    public DateTime HoldShelfExpiryDateUtc { get; set; }
}

public class UpcomingDeskEventDto
{
    public Guid EventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDateTimeUtc { get; set; }
    public string Venue { get; set; } = string.Empty;
    public int RegisteredCount { get; set; }
    public int MaxCapacity { get; set; }
}
