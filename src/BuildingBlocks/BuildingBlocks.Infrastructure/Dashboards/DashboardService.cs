using System.Diagnostics;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Dashboards;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Dashboards;

public class DashboardService : IDashboardService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<DashboardService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public DashboardService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<DashboardService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PlatformAdminDashboardDto>> GetPlatformAdminDashboardAsync(CancellationToken ct = default)
    {
        var isPlatformAdmin = string.Equals(_currentUser.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(_currentUser.Role, "PlatformAdmin", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(_currentUser.Role, "SystemAdmin", StringComparison.OrdinalIgnoreCase) ||
                              _currentUser.Permissions.Contains(Permissions.Dashboards.Platform);

        if (!isPlatformAdmin)
        {
            return Result.Failure<PlatformAdminDashboardDto>(
                Error.Unauthorized("Dashboard.Unauthorized", "Platform-level telemetry requires Platform Super Admin privileges."));
        }

        var sw = Stopwatch.StartNew();

        var tenants = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(ct);

        var totalTenants = tenants.Count;
        var activeTenants = tenants.Count(t => t.Status == "Active");
        var suspendedTenants = tenants.Count(t => t.Status != "Active");

        var totalInstitutions = await _dbContext.Institutions.IgnoreQueryFilters().CountAsync(ct);
        var totalLibraries = await _dbContext.Libraries.IgnoreQueryFilters().CountAsync(ct);
        var totalBranches = await _dbContext.Branches.IgnoreQueryFilters().CountAsync(ct);
        var totalUsers = await _dbContext.Users.IgnoreQueryFilters().CountAsync(ct);
        var totalGlobalBooks = await _dbContext.Books.IgnoreQueryFilters().CountAsync(ct);
        var totalGlobalCopies = await _dbContext.BookCopies.IgnoreQueryFilters().CountAsync(ct);

        sw.Stop();

        var recentTenants = tenants
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(5)
            .Select(t => new TenantSummaryMetricDto
            {
                TenantId = t.Id,
                Identifier = t.Code,
                Name = t.Name,
                Status = t.Status,
                UsersCount = _dbContext.Users.IgnoreQueryFilters().Count(u => u.TenantId == t.Id),
                BooksCount = _dbContext.Books.IgnoreQueryFilters().Count(b => b.TenantId == t.Id),
                CreatedAtUtc = t.CreatedAtUtc
            })
            .ToList();

        var dto = new PlatformAdminDashboardDto
        {
            TotalTenants = totalTenants,
            ActiveTenants = activeTenants,
            SuspendedTenants = suspendedTenants,
            TotalInstitutions = totalInstitutions,
            TotalLibraries = totalLibraries,
            TotalBranches = totalBranches,
            TotalPlatformUsers = totalUsers,
            TotalGlobalBooks = totalGlobalBooks,
            TotalGlobalCopies = totalGlobalCopies,
            SystemHealth = new SystemHealthSummaryDto
            {
                OverallStatus = "Operational",
                DatabaseHealthy = true,
                BackgroundWorkersHealthy = true,
                FileStorageHealthy = true,
                DatabaseLatencyMs = sw.Elapsed.TotalMilliseconds,
                LastCheckedUtc = DateTime.UtcNow
            },
            RecentTenants = recentTenants
        };

        return Result.Success(dto);
    }

    public async Task<Result<InstitutionAdminDashboardDto>> GetInstitutionAdminDashboardAsync(
        Guid? branchId = null,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var todayUtc = now.Date;

        var booksQuery = _dbContext.Books.AsNoTracking().Where(b => b.TenantId == CurrentTenantId);
        var copiesQuery = _dbContext.BookCopies.AsNoTracking().Where(c => c.TenantId == CurrentTenantId);
        var loansQuery = _dbContext.Loans.AsNoTracking().Where(l => l.TenantId == CurrentTenantId);
        var reservationsQuery = _dbContext.Reservations.AsNoTracking().Where(r => r.TenantId == CurrentTenantId);

        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            copiesQuery = copiesQuery.Where(c => c.BranchId == branchId.Value);
            loansQuery = loansQuery.Where(l => l.BranchId == branchId.Value);
            reservationsQuery = reservationsQuery.Where(r => r.BranchId == branchId.Value);
        }

        var totalBooks = await booksQuery.CountAsync(ct);
        var totalCopies = await copiesQuery.CountAsync(ct);
        var availableCopies = await copiesQuery.CountAsync(c => c.Status == "Available", ct);
        var borrowedCopies = await copiesQuery.CountAsync(c => c.Status == "Issued", ct);
        var reservedCopies = await copiesQuery.CountAsync(c => c.Status == "Reserved", ct);
        var lostOrDamagedCopies = await copiesQuery.CountAsync(c => c.Status == "Lost" || c.Status == "Damaged", ct);

        // Members
        var membersQuery = _dbContext.Members.AsNoTracking().Where(m => m.TenantId == CurrentTenantId);
        var totalMembers = await membersQuery.CountAsync(ct);
        var activeMembers = await membersQuery.CountAsync(m => m.Status == "Active", ct);
        var expiredMembers = await membersQuery.CountAsync(m => m.Status == "Expired", ct);

        // Circulation
        var issuesToday = await loansQuery.CountAsync(l => l.LoanDateUtc >= todayUtc, ct);
        var returnsToday = await loansQuery.CountAsync(l => l.ReturnDateUtc.HasValue && l.ReturnDateUtc.Value >= todayUtc, ct);
        var activeLoans = await loansQuery.CountAsync(l => l.Status == "Active" || l.Status == "Overdue", ct);
        var overdueLoans = await loansQuery.CountAsync(l => (l.Status == "Active" || l.Status == "Overdue") && l.DueDateUtc < now, ct);

        var renewalsToday = await _dbContext.LoanRenewals
            .AsNoTracking()
            .CountAsync(r => r.TenantId == CurrentTenantId && r.RenewalDateUtc >= todayUtc, ct);

        // Reservations
        var pendingReservations = await reservationsQuery.CountAsync(r => r.Status == "Queued", ct);
        var readyHolds = await reservationsQuery.CountAsync(r => r.Status == "ReadyForPickup", ct);

        // Financial
        var outstandingFines = await _dbContext.FineCharges
            .AsNoTracking()
            .Where(f => f.TenantId == CurrentTenantId && f.Status == "Unpaid")
            .SumAsync(f => f.Amount - f.PaidAmount - f.WaivedAmount, ct);

        var collectedFines = await _dbContext.Payments
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId && p.Status == "Completed")
            .SumAsync(p => p.Amount, ct);

        var waivedFines = await _dbContext.FineCharges
            .AsNoTracking()
            .Where(f => f.TenantId == CurrentTenantId && f.Status == "Waived")
            .SumAsync(f => f.WaivedAmount, ct);

        // Digital Library
        var totalDigital = await _dbContext.DigitalResources
            .AsNoTracking()
            .CountAsync(d => d.TenantId == CurrentTenantId, ct);

        var digitalAccessCount = await _dbContext.DigitalAccessLogs
            .AsNoTracking()
            .CountAsync(a => a.TenantId == CurrentTenantId, ct);

        // Branch Summaries
        var branches = await _dbContext.Branches
            .AsNoTracking()
            .Where(b => b.TenantId == CurrentTenantId && b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync(ct);

        var branchSummaries = new List<BranchOperationalSummaryDto>();
        foreach (var b in branches)
        {
            var bCopies = await _dbContext.BookCopies.AsNoTracking().CountAsync(c => c.TenantId == CurrentTenantId && c.BranchId == b.Id, ct);
            var bAvail = await _dbContext.BookCopies.AsNoTracking().CountAsync(c => c.TenantId == CurrentTenantId && c.BranchId == b.Id && c.Status == "Available", ct);
            var bLoans = await _dbContext.Loans.AsNoTracking().CountAsync(l => l.TenantId == CurrentTenantId && l.BranchId == b.Id && (l.Status == "Active" || l.Status == "Overdue"), ct);
            var bOverdue = await _dbContext.Loans.AsNoTracking().CountAsync(l => l.TenantId == CurrentTenantId && l.BranchId == b.Id && (l.Status == "Active" || l.Status == "Overdue") && l.DueDateUtc < now, ct);
            var bHolds = await _dbContext.Reservations.AsNoTracking().CountAsync(r => r.TenantId == CurrentTenantId && r.BranchId == b.Id && r.Status == "ReadyForPickup", ct);
            var bStaff = await _dbContext.Users.AsNoTracking().CountAsync(u => u.TenantId == CurrentTenantId && u.BranchId == b.Id, ct);

            branchSummaries.Add(new BranchOperationalSummaryDto
            {
                BranchId = b.Id,
                BranchName = b.Name,
                BranchCode = b.Code,
                TotalCopies = bCopies,
                AvailableCopies = bAvail,
                ActiveLoans = bLoans,
                OverdueLoans = bOverdue,
                ReadyHolds = bHolds,
                RegisteredStaffCount = bStaff
            });
        }

        var dto = new InstitutionAdminDashboardDto
        {
            TenantId = CurrentTenantId,
            TenantName = _tenantContext.TenantName ?? "Library Institution",
            TotalCatalogTitles = totalBooks,
            TotalPhysicalCopies = totalCopies,
            TotalAvailableCopies = availableCopies,
            TotalBorrowedCopies = borrowedCopies,
            TotalReservedCopies = reservedCopies,
            TotalLostOrDamagedCopies = lostOrDamagedCopies,
            TotalMembers = totalMembers,
            ActiveMembers = activeMembers,
            ExpiredMembers = expiredMembers,
            IssuesToday = issuesToday,
            ReturnsToday = returnsToday,
            RenewalsToday = renewalsToday,
            TotalActiveLoans = activeLoans,
            TotalOverdueLoans = overdueLoans,
            OverdueRatePercentage = activeLoans > 0 ? Math.Round((double)overdueLoans / activeLoans * 100, 1) : 0,
            TotalPendingReservations = pendingReservations,
            TotalHoldsReadyForPickup = readyHolds,
            TotalOutstandingFines = outstandingFines,
            TotalCollectedFines = collectedFines,
            TotalWaivedFines = waivedFines,
            TotalDigitalResources = totalDigital,
            TotalDigitalAccessEvents = digitalAccessCount,
            BranchSummaries = branchSummaries
        };

        return Result.Success(dto);
    }

    public async Task<Result<LibrarianDashboardDto>> GetLibrarianDashboardAsync(
        Guid? branchId = null,
        CancellationToken ct = default)
    {
        var targetBranchId = branchId ?? _currentUser.BranchId;

        if (!targetBranchId.HasValue || targetBranchId.Value == Guid.Empty)
        {
            targetBranchId = await _dbContext.Branches
                .AsNoTracking()
                .Where(b => b.TenantId == CurrentTenantId && b.IsActive)
                .Select(b => b.Id)
                .FirstOrDefaultAsync(ct);
        }

        var branchName = "Main Branch";
        if (targetBranchId.HasValue && targetBranchId.Value != Guid.Empty)
        {
            var branch = await _dbContext.Branches.FindAsync(new object[] { targetBranchId.Value }, ct);
            if (branch != null) branchName = branch.Name;
        }

        var now = DateTime.UtcNow;
        var todayUtc = now.Date;
        var bId = targetBranchId ?? Guid.Empty;

        var issuesToday = await _dbContext.Loans
            .AsNoTracking()
            .CountAsync(l => l.TenantId == CurrentTenantId && (bId == Guid.Empty || l.BranchId == bId) && l.LoanDateUtc >= todayUtc, ct);

        var returnsToday = await _dbContext.Loans
            .AsNoTracking()
            .CountAsync(l => l.TenantId == CurrentTenantId && (bId == Guid.Empty || l.BranchId == bId) && l.ReturnDateUtc.HasValue && l.ReturnDateUtc.Value >= todayUtc, ct);

        var renewalsToday = await _dbContext.LoanRenewals
            .AsNoTracking()
            .CountAsync(r => r.TenantId == CurrentTenantId && r.RenewalDateUtc >= todayUtc, ct);

        var totalBranchCopies = await _dbContext.BookCopies
            .AsNoTracking()
            .CountAsync(c => c.TenantId == CurrentTenantId && (bId == Guid.Empty || c.BranchId == bId), ct);

        var availableBranchCopies = await _dbContext.BookCopies
            .AsNoTracking()
            .CountAsync(c => c.TenantId == CurrentTenantId && (bId == Guid.Empty || c.BranchId == bId) && c.Status == "Available", ct);

        var readyHoldsCount = await _dbContext.Reservations
            .AsNoTracking()
            .CountAsync(r => r.TenantId == CurrentTenantId && (bId == Guid.Empty || r.BranchId == bId) && r.Status == "ReadyForPickup", ct);

        var pendingHoldsCount = await _dbContext.Reservations
            .AsNoTracking()
            .CountAsync(r => r.TenantId == CurrentTenantId && (bId == Guid.Empty || r.BranchId == bId) && r.Status == "Queued", ct);

        var overdueLoansCount = await _dbContext.Loans
            .AsNoTracking()
            .CountAsync(l => l.TenantId == CurrentTenantId && (bId == Guid.Empty || l.BranchId == bId) && (l.Status == "Active" || l.Status == "Overdue") && l.DueDateUtc < now, ct);

        var overdueLoans = await _dbContext.Loans
            .AsNoTracking()
            .Include(l => l.BookCopy)
                .ThenInclude(c => c!.Book)
            .Include(l => l.Member)
            .Where(l => l.TenantId == CurrentTenantId && (bId == Guid.Empty || l.BranchId == bId) && (l.Status == "Active" || l.Status == "Overdue") && l.DueDateUtc < now)
            .OrderBy(l => l.DueDateUtc)
            .Take(10)
            .ToListAsync(ct);

        var overdueAlerts = overdueLoans.Select(l => new OverdueAlertDto
        {
            LoanId = l.Id,
            MemberName = l.Member != null ? $"{l.Member.FirstName} {l.Member.LastName}" : "Unknown Member",
            MemberNumber = l.Member?.MembershipNumber ?? string.Empty,
            BookTitle = l.BookCopy?.Book?.Title ?? "Unknown Book",
            Barcode = l.BookCopy?.Barcode ?? string.Empty,
            DueDateUtc = l.DueDateUtc,
            DaysOverdue = (int)(now - l.DueDateUtc).TotalDays,
            CurrentFine = 0.50m * Math.Max(1, (int)(now - l.DueDateUtc).TotalDays)
        }).ToList();

        var readyHoldItems = await _dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.TenantId == CurrentTenantId && (bId == Guid.Empty || r.BranchId == bId) && r.Status == "ReadyForPickup")
            .OrderBy(r => r.PickupDeadlineUtc)
            .Take(10)
            .ToListAsync(ct);

        var readyHoldShelf = readyHoldItems.Select(r => new ReadyHoldDeskItemDto
        {
            ReservationId = r.Id,
            MemberName = r.Member != null ? $"{r.Member.FirstName} {r.Member.LastName}" : "Unknown Member",
            MemberNumber = r.Member?.MembershipNumber ?? string.Empty,
            BookTitle = r.Book?.Title ?? "Unknown Book",
            Barcode = "HOLD-STAGE",
            HoldReadySinceUtc = r.ReservedDateUtc,
            HoldShelfExpiryDateUtc = r.PickupDeadlineUtc ?? now.AddDays(7)
        }).ToList();

        var upcomingEvents = await _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId && (bId == Guid.Empty || e.BranchId == bId) && e.StartDateTimeUtc >= now && e.StartDateTimeUtc <= now.AddDays(7) && e.Status == "Published")
            .OrderBy(e => e.StartDateTimeUtc)
            .Take(5)
            .Select(e => new UpcomingDeskEventDto
            {
                EventId = e.Id,
                Title = e.Title,
                StartDateTimeUtc = e.StartDateTimeUtc,
                Venue = e.Venue ?? "Main Hall",
                RegisteredCount = e.CurrentRegisteredCount,
                MaxCapacity = e.MaxCapacity
            })
            .ToListAsync(ct);

        var dto = new LibrarianDashboardDto
        {
            BranchId = bId,
            BranchName = branchName,
            IssuesToday = issuesToday,
            ReturnsToday = returnsToday,
            RenewalsToday = renewalsToday,
            TotalBranchCopies = totalBranchCopies,
            AvailableBranchCopies = availableBranchCopies,
            ReadyHoldsCount = readyHoldsCount,
            PendingHoldsCount = pendingHoldsCount,
            OverdueLoansCount = overdueLoansCount,
            TopOverdueAlerts = overdueAlerts,
            ReadyHoldShelfItems = readyHoldShelf,
            UpcomingEvents = upcomingEvents
        };

        return Result.Success(dto);
    }
}
