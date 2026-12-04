using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Analytics;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Analytics;

public class AnalyticsService : IAnalyticsService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AnalyticsService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public AnalyticsService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<AnalyticsService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<CirculationAnalyticsDto>> GetCirculationAnalyticsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        Guid? branchId = null,
        CancellationToken ct = default)
    {
        var start = fromDate ?? DateTime.UtcNow.AddDays(-30);
        var end = toDate ?? DateTime.UtcNow;
        var now = DateTime.UtcNow;
        var hasBranchFilter = branchId.HasValue && branchId.Value != Guid.Empty;

        var loansQuery = _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.TenantId == CurrentTenantId && l.LoanDateUtc >= start && l.LoanDateUtc <= end);

        if (hasBranchFilter)
        {
            loansQuery = loansQuery.Where(l => l.BranchId == branchId!.Value);
        }

        var loans = await loansQuery.ToListAsync(ct);

        var copyIds = loans.Select(l => l.BookCopyId).Distinct().ToList();
        var copiesMap = await _dbContext.BookCopies
            .AsNoTracking()
            .Where(c => c.TenantId == CurrentTenantId && copyIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, ct);

        var bookIds = copiesMap.Values.Select(c => c.BookId).Distinct().ToList();
        var booksMap = await _dbContext.Books
            .AsNoTracking()
            .Where(b => b.TenantId == CurrentTenantId && bookIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, ct);

        var categoriesMap = await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.TenantId == CurrentTenantId)
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);

        var primaryAuthorsByBook = await _dbContext.BookAuthors
            .AsNoTracking()
            .Where(ba => bookIds.Contains(ba.BookId))
            .OrderBy(ba => ba.OrderIndex)
            .Join(
                _dbContext.Authors.AsNoTracking().Where(a => a.TenantId == CurrentTenantId),
                ba => ba.AuthorId,
                a => a.Id,
                (ba, a) => new { ba.BookId, a.FullName })
            .ToListAsync(ct);

        var authorLookup = primaryAuthorsByBook
            .GroupBy(x => x.BookId)
            .ToDictionary(g => g.Key, g => g.First().FullName);

        var groupByMonth = (end - start).TotalDays > 45;
        var trends = groupByMonth
            ? loans
                .GroupBy(l => new { l.LoanDateUtc.Year, l.LoanDateUtc.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new TimeSeriesPointDto
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    PrimaryValue = g.Count(),
                    SecondaryValue = g.Count(l => l.ReturnDateUtc.HasValue)
                })
                .ToList()
            : loans
                .GroupBy(l => l.LoanDateUtc.Date)
                .OrderBy(g => g.Key)
                .Select(g => new TimeSeriesPointDto
                {
                    Period = g.Key.ToString("yyyy-MM-dd"),
                    PrimaryValue = g.Count(),
                    SecondaryValue = g.Count(l => l.ReturnDateUtc.HasValue)
                })
                .ToList();

        var topBooks = loans
            .Where(l => copiesMap.ContainsKey(l.BookCopyId) && booksMap.ContainsKey(copiesMap[l.BookCopyId].BookId))
            .GroupBy(l => booksMap[copiesMap[l.BookCopyId].BookId])
            .OrderByDescending(g => g.Count())
            .Take(10)
            .Select(g =>
            {
                var book = g.Key;
                return new TopBorrowedBookDto
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Author = authorLookup.TryGetValue(book.Id, out var auth) ? auth : "Catalog Contributor",
                    Isbn = book.ISBN13 ?? book.ISBN10,
                    BorrowCount = g.Count()
                };
            })
            .ToList();

        var loansByCategory = BuildDistribution(
            loans,
            l =>
            {
                if (copiesMap.TryGetValue(l.BookCopyId, out var copy) &&
                    booksMap.TryGetValue(copy.BookId, out var book) &&
                    book.CategoryId.HasValue &&
                    categoriesMap.TryGetValue(book.CategoryId.Value, out var catName))
                {
                    return catName;
                }
                return "Uncategorized";
            });

        var branches = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => b.TenantId == CurrentTenantId)
            .ToDictionaryAsync(b => b.Id, b => b.Name, ct);

        var loansByBranch = BuildDistribution(
            loans,
            l => branches.TryGetValue(l.BranchId, out var name) ? name : "Unknown Branch");

        var loanStatusBreakdown = BuildDistribution(
            loans,
            l =>
            {
                if (l.ReturnDateUtc.HasValue || l.Status == "Returned")
                    return "Returned";
                if (l.Status == "Overdue" || l.DueDateUtc < now)
                    return "Overdue";
                return string.IsNullOrWhiteSpace(l.Status) ? "Active" : l.Status;
            });

        // Open circulation snapshot across tenant (optionally filtered by branch)
        var openLoansQuery = _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.TenantId == CurrentTenantId && !l.ReturnDateUtc.HasValue && l.Status != "Returned");

        if (hasBranchFilter)
        {
            openLoansQuery = openLoansQuery.Where(l => l.BranchId == branchId!.Value);
        }

        var openLoans = await openLoansQuery.ToListAsync(ct);
        var activeLoansCount = openLoans.Count;
        var overdueLoansCount = openLoans.Count(l => l.Status == "Overdue" || l.DueDateUtc < now);

        var returnedLoans = loans.Where(l => l.ReturnDateUtc.HasValue).ToList();
        var onTimeReturns = returnedLoans.Count(l => l.ReturnDateUtc!.Value <= l.DueDateUtc);
        var avgDuration = returnedLoans
            .Select(l => Math.Max(0, (l.ReturnDateUtc!.Value - l.LoanDateUtc).TotalDays))
            .DefaultIfEmpty(0)
            .Average();

        // Reservations & hold fulfillment
        var reservationsQuery = _dbContext.Reservations
            .AsNoTracking()
            .Where(r => r.TenantId == CurrentTenantId);

        if (hasBranchFilter)
        {
            reservationsQuery = reservationsQuery.Where(r => r.BranchId == branchId!.Value);
        }

        var reservations = await reservationsQuery.ToListAsync(ct);
        var activeReservationsCount = reservations.Count(r =>
            r.Status is "Queued" or "Allocated" or "ReadyForPickup");
        var periodReservations = reservations
            .Where(r => r.ReservedDateUtc >= start && r.ReservedDateUtc <= end)
            .ToList();
        var fulfilledReservations = periodReservations.Count(r => r.Status == "Fulfilled");

        // Total active copies for turnover ratio
        var copiesQuery = _dbContext.BookCopies
            .AsNoTracking()
            .Where(c => c.TenantId == CurrentTenantId && c.IsActive);

        if (hasBranchFilter)
        {
            copiesQuery = copiesQuery.Where(c => c.BranchId == branchId!.Value);
        }

        var totalActiveCopies = await copiesQuery.CountAsync(ct);

        var dto = new CirculationAnalyticsDto
        {
            CirculationTrends = trends,
            TopBorrowedBooks = topBooks,
            LoansByCategory = loansByCategory,
            LoansByBranch = loansByBranch,
            LoanStatusBreakdown = loanStatusBreakdown,
            TotalLoansInPeriod = loans.Count,
            TotalReturnsInPeriod = returnedLoans.Count,
            AverageLoanDurationDays = Math.Round(avgDuration, 1),
            ActiveLoansCount = activeLoansCount,
            OverdueLoansCount = overdueLoansCount,
            OverdueRatePercentage = ToPercentage(overdueLoansCount, activeLoansCount),
            OnTimeReturnRatePercentage = ToPercentage(onTimeReturns, returnedLoans.Count),
            TotalRenewalsInPeriod = loans.Sum(l => l.RenewalCount),
            ActiveReservationsCount = activeReservationsCount,
            FulfilledReservationsInPeriod = fulfilledReservations,
            HoldFulfillmentRatePercentage = ToPercentage(fulfilledReservations, periodReservations.Count),
            CollectionTurnoverRate = totalActiveCopies > 0
                ? Math.Round((double)loans.Count / totalActiveCopies, 2)
                : 0
        };

        return Result.Success(dto);
    }

    public async Task<Result<CatalogAnalyticsDto>> GetCatalogAnalyticsAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var books = await _dbContext.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Where(b => b.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var copiesQuery = _dbContext.BookCopies
            .AsNoTracking()
            .Where(c => c.TenantId == CurrentTenantId);

        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            copiesQuery = copiesQuery.Where(c => c.BranchId == branchId.Value);
        }

        var copies = await copiesQuery.ToListAsync(ct);

        var totalTitles = books.Count;
        var totalCopies = copies.Count;

        var formats = BuildDistribution(books, b => string.IsNullOrWhiteSpace(b.Edition) ? "Standard" : b.Edition!);
        var languages = BuildDistribution(books, b => string.IsNullOrWhiteSpace(b.Language) ? "Unknown" : b.Language);
        var categories = BuildDistribution(books, b => b.Category?.Name ?? "Uncategorized");
        var publishers = BuildDistribution(books, b => b.Publisher?.Name ?? "Independent / Unassigned")
            .Take(8)
            .ToList();

        var copyStatuses = BuildDistribution(copies, c => string.IsNullOrWhiteSpace(c.Status) ? "Available" : c.Status);
        var conditions = BuildDistribution(copies, c => string.IsNullOrWhiteSpace(c.Condition) ? "Good" : c.Condition);

        var availableCopies = copies.Count(c => c.Status == "Available");
        var issuedCopies = copies.Count(c => c.Status == "Issued");
        var reservedCopies = copies.Count(c => c.Status == "Reserved");
        var maintenanceOrLostCopies = copies.Count(c =>
            c.Status is "UnderRepair" or "Maintenance" or "Lost" or "Damaged" or "Withdrawn");

        var monthBuckets = BuildLastMonths(DateTime.UtcNow, 6);
        var growth = monthBuckets.Select(m => new TimeSeriesPointDto
        {
            Period = m.Label,
            PrimaryValue = books.Count(b => b.CreatedAtUtc.Year == m.Year && b.CreatedAtUtc.Month == m.Month),
            SecondaryValue = copies.Count(c => c.AcquisitionDate.Year == m.Year && c.AcquisitionDate.Month == m.Month)
        }).ToList();

        var completedStocktakes = await _dbContext.StocktakeSessions
            .AsNoTracking()
            .CountAsync(s => s.TenantId == CurrentTenantId && s.Status == "Completed", ct);

        var dto = new CatalogAnalyticsDto
        {
            TotalUniqueTitles = totalTitles,
            TotalCopies = totalCopies,
            AvailableCopiesCount = availableCopies,
            IssuedCopiesCount = issuedCopies,
            ReservedCopiesCount = reservedCopies,
            MaintenanceOrLostCopiesCount = maintenanceOrLostCopies,
            UtilizationRatePercentage = ToPercentage(issuedCopies + reservedCopies, totalCopies),
            TotalCollectionValue = copies.Sum(c => c.Price),
            CompletedStocktakesCount = completedStocktakes,
            FormatBreakdown = formats,
            LanguageBreakdown = languages,
            CategoryBreakdown = categories,
            CopyStatusBreakdown = copyStatuses,
            ConditionBreakdown = conditions,
            PublisherBreakdown = publishers,
            CollectionGrowth = growth
        };

        return Result.Success(dto);
    }

    public async Task<Result<MemberAnalyticsDto>> GetMemberAnalyticsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var members = await _dbContext.Members
            .AsNoTracking()
            .Where(m => m.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var branchNames = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => b.TenantId == CurrentTenantId)
            .ToDictionaryAsync(b => b.Id, b => b.Name, ct);

        var membershipTypes = await _dbContext.MembershipTypes
            .AsNoTracking()
            .Where(mt => mt.TenantId == CurrentTenantId)
            .ToDictionaryAsync(mt => mt.Id, mt => mt.Name, ct);

        var total = members.Count;
        var active = members.Count(m => m.Status == "Active");
        var suspended = members.Count(m => m.Status == "Suspended");

        var statusDist = BuildDistribution(members, m => string.IsNullOrWhiteSpace(m.Status) ? "Unknown" : m.Status);
        var typeDist = BuildDistribution(members, m =>
            !string.IsNullOrWhiteSpace(m.MemberCategory)
                ? m.MemberCategory
                : (membershipTypes.TryGetValue(m.MembershipTypeId, out var mtName) ? mtName : "Standard"));
        var branchDist = BuildDistribution(members, m =>
            m.BranchId.HasValue && branchNames.TryGetValue(m.BranchId.Value, out var bName)
                ? bName
                : "Main Campus Branch");

        var recentLoans = await _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.TenantId == CurrentTenantId && l.LoanDateUtc >= now.AddDays(-90))
            .Select(l => new { l.MemberId, l.Status, l.ReturnDateUtc })
            .ToListAsync(ct);

        var borrowingPatronsCount = recentLoans.Select(l => l.MemberId).Distinct().Count();
        var delinquentPatronsCount = members.Count(m => m.OverdueLoansCount > 0 || m.OutstandingFineBalance > 0m);
        var expiringSoonCount = members.Count(m =>
            m.Status == "Active" &&
            m.MembershipExpiryDate >= now &&
            m.MembershipExpiryDate <= now.AddDays(30));

        var activeCardsCount = await _dbContext.LibraryCards
            .AsNoTracking()
            .CountAsync(c => c.TenantId == CurrentTenantId && c.Status == "Active", ct);

        var monthBuckets = BuildLastMonths(now, 6);
        var growth = monthBuckets.Select(m =>
        {
            var newJoined = members.Count(x =>
                x.MembershipStartDate.Year == m.Year && x.MembershipStartDate.Month == m.Month);
            var cumulative = members.Count(x =>
                x.MembershipStartDate.Year < m.Year ||
                (x.MembershipStartDate.Year == m.Year && x.MembershipStartDate.Month <= m.Month));
            return new TimeSeriesPointDto
            {
                Period = m.Label,
                PrimaryValue = newJoined,
                SecondaryValue = cumulative
            };
        }).ToList();

        var dto = new MemberAnalyticsDto
        {
            TotalMembers = total,
            ActiveMembers = active,
            ActivePercentage = ToPercentage(active, total),
            SuspendedMembers = suspended,
            BorrowingPatronsCount = borrowingPatronsCount,
            AverageLoansPerMember = active > 0 ? Math.Round((double)recentLoans.Count / active, 1) : 0,
            DelinquentPatronsCount = delinquentPatronsCount,
            ExpiringSoonCount = expiringSoonCount,
            ActiveLibraryCardsCount = activeCardsCount,
            StatusBreakdown = statusDist,
            MembershipTypeBreakdown = typeDist,
            MembersByBranch = branchDist,
            MembershipGrowth = growth
        };

        return Result.Success(dto);
    }

    public async Task<Result<FinancialAnalyticsDto>> GetFinancialAnalyticsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default)
    {
        var start = fromDate ?? DateTime.UtcNow.AddDays(-30);
        var end = toDate ?? DateTime.UtcNow;

        var allFines = await _dbContext.FineCharges
            .AsNoTracking()
            .Where(f => f.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var allPayments = await _dbContext.Payments
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var fines = allFines.Where(f => f.ChargeDateUtc >= start && f.ChargeDateUtc <= end).ToList();
        var payments = allPayments.Where(p => p.PaymentDateUtc >= start && p.PaymentDateUtc <= end).ToList();

        var totalAssessed = fines.Sum(f => f.Amount);
        var completedPayments = payments.Where(p => p.Status == "Completed").ToList();
        var totalCollected = completedPayments.Sum(p => p.Amount);
        var totalWaived = fines.Sum(f => f.WaivedAmount);
        var pendingFines = fines.Where(f => f.Status is "Unpaid" or "PartiallyPaid").ToList();
        var totalOutstanding = pendingFines.Sum(f => Math.Max(0m, f.Amount - f.PaidAmount - f.WaivedAmount));

        var typeDist = fines
            .GroupBy(f => f.Reason)
            .Select(g =>
            {
                var amount = g.Sum(f => f.Amount);
                return new DistributionItemDto
                {
                    Label = g.Key,
                    Count = g.Count(),
                    Amount = amount,
                    Percentage = totalAssessed > 0 ? Math.Round((double)(amount / totalAssessed * 100m), 1) : 0
                };
            })
            .OrderByDescending(d => d.Amount ?? 0m)
            .ToList();

        var now = DateTime.UtcNow;
        var agingBuckets = new (string Label, Func<double, bool> Predicate)[]
        {
            ("0-30 Days", d => d <= 30),
            ("31-60 Days", d => d > 30 && d <= 60),
            ("61-90 Days", d => d > 60 && d <= 90),
            ("90+ Days", d => d > 90)
        };

        var aging = agingBuckets.Select(bucket =>
        {
            var matched = pendingFines
                .Where(f => bucket.Predicate((now - f.ChargeDateUtc).TotalDays))
                .ToList();
            var amt = matched.Sum(f => Math.Max(0m, f.Amount - f.PaidAmount - f.WaivedAmount));
            return new DistributionItemDto
            {
                Label = bucket.Label,
                Count = matched.Count,
                Amount = amt,
                Percentage = totalOutstanding > 0 ? Math.Round((double)(amt / totalOutstanding * 100m), 1) : 0
            };
        }).ToList();

        var paymentMethods = completedPayments
            .GroupBy(p => string.IsNullOrWhiteSpace(p.PaymentMethod) ? "Cash" : p.PaymentMethod)
            .Select(g =>
            {
                var amt = g.Sum(p => p.Amount);
                return new DistributionItemDto
                {
                    Label = g.Key,
                    Count = g.Count(),
                    Amount = amt,
                    Percentage = totalCollected > 0 ? Math.Round((double)(amt / totalCollected * 100m), 1) : 0
                };
            })
            .OrderByDescending(d => d.Amount ?? 0m)
            .ToList();

        // Monthly comparison across last 6 months ending at 'end'
        var monthBuckets = BuildLastMonths(end, 6);
        var monthlyComparison = monthBuckets.Select(m => new TimeSeriesPointDto
        {
            Period = m.Label,
            PrimaryValue = (double)allFines
                .Where(f => f.ChargeDateUtc.Year == m.Year && f.ChargeDateUtc.Month == m.Month)
                .Sum(f => f.Amount),
            SecondaryValue = (double)allPayments
                .Where(p => p.Status == "Completed" && p.PaymentDateUtc.Year == m.Year && p.PaymentDateUtc.Month == m.Month)
                .Sum(p => p.Amount)
        }).ToList();

        var purchaseOrders = await _dbContext.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.TenantId == CurrentTenantId && po.Status != "Cancelled" && po.OrderDateUtc >= start && po.OrderDateUtc <= end)
            .ToListAsync(ct);

        var dto = new FinancialAnalyticsDto
        {
            MonthlyAssessedVsCollected = monthlyComparison,
            TotalAssessedAmount = totalAssessed,
            TotalCollectedAmount = totalCollected,
            TotalWaivedAmount = totalWaived,
            TotalOutstandingAmount = totalOutstanding,
            CollectionRatePercentage = totalAssessed > 0
                ? Math.Round((double)(totalCollected / totalAssessed * 100m), 1)
                : 0,
            WaiverRatePercentage = totalAssessed > 0
                ? Math.Round((double)(totalWaived / totalAssessed * 100m), 1)
                : 0,
            TotalTransactionsCount = completedPayments.Count,
            UnpaidAccountsCount = pendingFines.Select(f => f.MemberId).Distinct().Count(),
            AverageFineAmount = fines.Count > 0 ? Math.Round(totalAssessed / fines.Count, 2) : 0m,
            TotalProcurementSpend = purchaseOrders.Sum(po => po.TotalAmount),
            PurchaseOrdersCount = purchaseOrders.Count,
            FineTypeBreakdown = typeDist,
            AgingBreakdown = aging,
            PaymentMethodBreakdown = paymentMethods
        };

        return Result.Success(dto);
    }

    public async Task<Result<DigitalAndEventsAnalyticsDto>> GetDigitalAndEventsAnalyticsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var accessLogs = await _dbContext.DigitalAccessLogs
            .AsNoTracking()
            .Where(l => l.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var totalDigitalDownloads = accessLogs.Count(l => l.Action == "Download");
        var totalDigitalViews = accessLogs.Count(l => l.Action is "View" or "Stream" or "Preview");

        var digitalResources = await _dbContext.DigitalResources
            .AsNoTracking()
            .Where(d => d.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var digitalFormatDist = BuildDistribution(
            digitalResources,
            d => string.IsNullOrWhiteSpace(d.FileFormat) ? "PDF" : d.FileFormat);

        var monthBuckets = BuildLastMonths(now, 6);
        var monthlyDigitalUsage = monthBuckets.Select(m => new TimeSeriesPointDto
        {
            Period = m.Label,
            PrimaryValue = accessLogs.Count(l =>
                l.AccessTimeUtc.Year == m.Year && l.AccessTimeUtc.Month == m.Month &&
                l.Action is "View" or "Stream" or "Preview"),
            SecondaryValue = accessLogs.Count(l =>
                l.AccessTimeUtc.Year == m.Year && l.AccessTimeUtc.Month == m.Month &&
                l.Action == "Download")
        }).ToList();

        var events = await _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var totalRegistrations = events.Sum(e => e.CurrentRegisteredCount);
        var totalAttendees = events.Sum(e => e.CurrentAttendedCount);
        var attendanceRate = ToPercentage(totalAttendees, totalRegistrations);

        var totalEventWeight = totalAttendees > 0 ? totalAttendees : events.Count;
        var eventCategoryDist = events
            .GroupBy(e => string.IsNullOrWhiteSpace(e.Category) ? "General" : e.Category)
            .Select(g =>
            {
                var count = totalAttendees > 0 ? g.Sum(e => e.CurrentAttendedCount) : g.Count();
                return new DistributionItemDto
                {
                    Label = g.Key,
                    Count = count,
                    Percentage = ToPercentage(count, totalEventWeight)
                };
            })
            .OrderByDescending(d => d.Count)
            .ToList();

        var programs = await _dbContext.ReadingPrograms
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId)
            .ToListAsync(ct);

        var totalEnrolled = programs.Sum(p => p.EnrolledMembersCount);
        var totalCompleted = programs.Sum(p => p.CompletedMembersCount);

        var dto = new DigitalAndEventsAnalyticsDto
        {
            MonthlyDigitalUsage = monthlyDigitalUsage,
            TotalDigitalTitles = digitalResources.Count,
            TotalDigitalViews = totalDigitalViews,
            TotalDigitalDownloads = totalDigitalDownloads,
            DigitalAccessByFormat = digitalFormatDist,
            TotalEventsCount = events.Count,
            UpcomingEventsCount = events.Count(e => e.StartDateTimeUtc >= now && e.Status != "Cancelled"),
            TotalEventRegistrations = totalRegistrations,
            TotalEventAttendees = totalAttendees,
            EventAttendanceRate = attendanceRate,
            EventAttendanceByCategory = eventCategoryDist,
            ReadingProgramEnrollments = totalEnrolled,
            ReadingProgramCompletions = totalCompleted,
            ReadingProgramCompletionRate = ToPercentage(totalCompleted, totalEnrolled)
        };

        return Result.Success(dto);
    }

    public async Task<Result<ComprehensiveAnalyticsDto>> GetComprehensiveAnalyticsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        Guid? branchId = null,
        CancellationToken ct = default)
    {
        var circ = await GetCirculationAnalyticsAsync(fromDate, toDate, branchId, ct);
        var cat = await GetCatalogAnalyticsAsync(branchId, ct);
        var mem = await GetMemberAnalyticsAsync(ct);
        var fin = await GetFinancialAnalyticsAsync(fromDate, toDate, ct);
        var dig = await GetDigitalAndEventsAnalyticsAsync(ct);

        var dto = new ComprehensiveAnalyticsDto
        {
            Circulation = circ.Value,
            Catalog = cat.Value,
            Members = mem.Value,
            Financial = fin.Value,
            DigitalAndEvents = dig.Value
        };

        return Result.Success(dto);
    }

    private static double ToPercentage(double part, double total)
        => total > 0 ? Math.Round(part / total * 100.0, 1) : 0;

    private static List<DistributionItemDto> BuildDistribution<T>(IEnumerable<T> source, Func<T, string> keySelector)
    {
        var items = source.ToList();
        var total = items.Count;
        return items
            .GroupBy(keySelector)
            .Select(g => new DistributionItemDto
            {
                Label = g.Key,
                Count = g.Count(),
                Percentage = ToPercentage(g.Count(), total)
            })
            .OrderByDescending(d => d.Count)
            .ToList();
    }

    private static List<(int Year, int Month, string Label)> BuildLastMonths(DateTime anchorUtc, int count)
    {
        var result = new List<(int Year, int Month, string Label)>(count);
        var cursor = new DateTime(anchorUtc.Year, anchorUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-(count - 1));
        for (var i = 0; i < count; i++)
        {
            result.Add((cursor.Year, cursor.Month, $"{cursor.Year}-{cursor.Month:D2}"));
            cursor = cursor.AddMonths(1);
        }
        return result;
    }
}
