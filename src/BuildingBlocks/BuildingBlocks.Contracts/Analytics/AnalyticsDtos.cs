namespace LMS.BuildingBlocks.Contracts.Analytics;

public class TimeSeriesPointDto
{
    public string Period { get; set; } = string.Empty; // e.g. "2026-11-20" or "2026-11"
    public double PrimaryValue { get; set; }
    public double SecondaryValue { get; set; }
}

public class DistributionItemDto
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal? Amount { get; set; }
    public double Percentage { get; set; }
}

public class TopBorrowedBookDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public int BorrowCount { get; set; }
}

public class CirculationAnalyticsDto
{
    public List<TimeSeriesPointDto> CirculationTrends { get; set; } = new();
    public List<TopBorrowedBookDto> TopBorrowedBooks { get; set; } = new();
    public List<DistributionItemDto> LoansByCategory { get; set; } = new();
    public List<DistributionItemDto> LoansByBranch { get; set; } = new();
    public List<DistributionItemDto> LoanStatusBreakdown { get; set; } = new();
    public int TotalLoansInPeriod { get; set; }
    public int TotalReturnsInPeriod { get; set; }
    public double AverageLoanDurationDays { get; set; }
    public int ActiveLoansCount { get; set; }
    public int OverdueLoansCount { get; set; }
    public double OverdueRatePercentage { get; set; }
    public double OnTimeReturnRatePercentage { get; set; }
    public int TotalRenewalsInPeriod { get; set; }
    public int ActiveReservationsCount { get; set; }
    public int FulfilledReservationsInPeriod { get; set; }
    public double HoldFulfillmentRatePercentage { get; set; }
    public double CollectionTurnoverRate { get; set; }
}

public class CatalogAnalyticsDto
{
    public List<TimeSeriesPointDto> CollectionGrowth { get; set; } = new();
    public List<DistributionItemDto> FormatBreakdown { get; set; } = new();
    public List<DistributionItemDto> LanguageBreakdown { get; set; } = new();
    public List<DistributionItemDto> CategoryBreakdown { get; set; } = new();
    public List<DistributionItemDto> CopyStatusBreakdown { get; set; } = new();
    public List<DistributionItemDto> ConditionBreakdown { get; set; } = new();
    public List<DistributionItemDto> PublisherBreakdown { get; set; } = new();
    public int TotalUniqueTitles { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopiesCount { get; set; }
    public int IssuedCopiesCount { get; set; }
    public int ReservedCopiesCount { get; set; }
    public int MaintenanceOrLostCopiesCount { get; set; }
    public double UtilizationRatePercentage { get; set; }
    public decimal TotalCollectionValue { get; set; }
    public int CompletedStocktakesCount { get; set; }
}

public class MemberAnalyticsDto
{
    public List<TimeSeriesPointDto> MembershipGrowth { get; set; } = new();
    public List<DistributionItemDto> StatusBreakdown { get; set; } = new();
    public List<DistributionItemDto> MembershipTypeBreakdown { get; set; } = new();
    public List<DistributionItemDto> MembersByBranch { get; set; } = new();
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public double ActivePercentage { get; set; }
    public int SuspendedMembers { get; set; }
    public int BorrowingPatronsCount { get; set; }
    public double AverageLoansPerMember { get; set; }
    public int DelinquentPatronsCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int ActiveLibraryCardsCount { get; set; }
}

public class FinancialAnalyticsDto
{
    public List<TimeSeriesPointDto> MonthlyAssessedVsCollected { get; set; } = new();
    public List<DistributionItemDto> FineTypeBreakdown { get; set; } = new();
    public List<DistributionItemDto> AgingBreakdown { get; set; } = new(); // 0-30 days, 31-60 days, 61-90 days, 90+ days
    public List<DistributionItemDto> PaymentMethodBreakdown { get; set; } = new();
    public decimal TotalAssessedAmount { get; set; }
    public decimal TotalCollectedAmount { get; set; }
    public decimal TotalWaivedAmount { get; set; }
    public decimal TotalOutstandingAmount { get; set; }
    public double CollectionRatePercentage { get; set; }
    public double WaiverRatePercentage { get; set; }
    public int TotalTransactionsCount { get; set; }
    public int UnpaidAccountsCount { get; set; }
    public decimal AverageFineAmount { get; set; }
    public decimal TotalProcurementSpend { get; set; }
    public int PurchaseOrdersCount { get; set; }
}

public class DigitalAndEventsAnalyticsDto
{
    public List<TimeSeriesPointDto> MonthlyDigitalUsage { get; set; } = new();
    public List<DistributionItemDto> DigitalAccessByFormat { get; set; } = new();
    public List<DistributionItemDto> EventAttendanceByCategory { get; set; } = new();
    public int TotalDigitalTitles { get; set; }
    public int TotalDigitalViews { get; set; }
    public int TotalDigitalDownloads { get; set; }
    public int TotalEventsCount { get; set; }
    public int UpcomingEventsCount { get; set; }
    public int TotalEventRegistrations { get; set; }
    public int TotalEventAttendees { get; set; }
    public double EventAttendanceRate { get; set; }
    public int ReadingProgramEnrollments { get; set; }
    public int ReadingProgramCompletions { get; set; }
    public double ReadingProgramCompletionRate { get; set; }
}

public class ComprehensiveAnalyticsDto
{
    public CirculationAnalyticsDto Circulation { get; set; } = new();
    public CatalogAnalyticsDto Catalog { get; set; } = new();
    public MemberAnalyticsDto Members { get; set; } = new();
    public FinancialAnalyticsDto Financial { get; set; } = new();
    public DigitalAndEventsAnalyticsDto DigitalAndEvents { get; set; } = new();
}
