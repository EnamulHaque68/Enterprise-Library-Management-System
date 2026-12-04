using System.Text;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Reports;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Reports;

public class ReportService : IReportService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ReportService> _logger;

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public ReportService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<ReportService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public Task<Result<List<ReportDefinitionDto>>> GetReportCatalogueAsync(CancellationToken ct = default)
    {
        var catalogue = new List<ReportDefinitionDto>
        {
            new()
            {
                ReportKey = "daily-circulation",
                Title = "Daily Circulation Summary",
                Category = "Circulation",
                Description = "Daily summary of checkouts, returns, and renewals across branches.",
                SupportedFilters = new() { "DateRange", "Branch" },
                ColumnNames = new() { "Date", "IssuesCount", "ReturnsCount", "ActiveLoans" }
            },
            new()
            {
                ReportKey = "issue-return",
                Title = "Issue & Return Detailed Log",
                Category = "Circulation",
                Description = "Granular transactional log of all book checkouts and returns with member & copy info.",
                SupportedFilters = new() { "DateRange", "Branch", "SearchTerm" },
                ColumnNames = new() { "BookTitle", "Barcode", "MemberName", "MemberNumber", "Status", "IssuedAt", "ReturnedAt" }
            },
            new()
            {
                ReportKey = "overdue-books",
                Title = "Overdue Books & Aging Report",
                Category = "Circulation",
                Description = "All currently overdue loans with days overdue and calculated accrued fine amount.",
                SupportedFilters = new() { "Branch", "SearchTerm" },
                ColumnNames = new() { "BookTitle", "Barcode", "MemberName", "Email", "DueDate", "DaysOverdue", "FineAmount" }
            },
            new()
            {
                ReportKey = "active-loans",
                Title = "Active Loans Inventory",
                Category = "Circulation",
                Description = "Currently active loans across all library locations.",
                SupportedFilters = new() { "Branch", "SearchTerm" },
                ColumnNames = new() { "BookTitle", "Barcode", "MemberName", "IssuedDate", "DueDate", "Status" }
            },
            new()
            {
                ReportKey = "reservations",
                Title = "Hold Requests & Queue Report",
                Category = "Circulation",
                Description = "Pending, allocated, and expired holds with member and staging shelf details.",
                SupportedFilters = new() { "Branch", "Status" },
                ColumnNames = new() { "BookTitle", "MemberName", "Status", "QueuePosition", "HoldPlacedDate", "HoldExpiryDate" }
            },
            new()
            {
                ReportKey = "available-copies",
                Title = "Available Copies Report",
                Category = "Inventory",
                Description = "Physical copies currently available for circulation on shelf.",
                SupportedFilters = new() { "Branch", "Category" },
                ColumnNames = new() { "BookTitle", "Barcode", "AccessionNumber", "Price", "Condition", "Status" }
            },
            new()
            {
                ReportKey = "lost-damaged",
                Title = "Lost, Damaged & Maintenance Copies",
                Category = "Inventory",
                Description = "Physical copies removed or flagged with damage, repair, or lost status.",
                SupportedFilters = new() { "Branch", "Status" },
                ColumnNames = new() { "BookTitle", "Barcode", "AccessionNumber", "Status", "Condition", "Price" }
            },
            new()
            {
                ReportKey = "membership-status",
                Title = "Membership Status & Roster",
                Category = "Members",
                Description = "Member accounts categorized by status (Active, Inactive, Expired, Suspended).",
                SupportedFilters = new() { "Status", "SearchTerm" },
                ColumnNames = new() { "FullName", "MembershipNumber", "Email", "Status", "JoinedDate" }
            },
            new()
            {
                ReportKey = "new-members",
                Title = "New Member Registrations",
                Category = "Members",
                Description = "Patron accounts registered within the selected time window.",
                SupportedFilters = new() { "DateRange" },
                ColumnNames = new() { "FullName", "MembershipNumber", "Email", "JoinedDate" }
            },
            new()
            {
                ReportKey = "event-participation",
                Title = "Event Participation & Attendance",
                Category = "Events",
                Description = "Library events, attendee capacity, registrations, and checked-in attendance.",
                SupportedFilters = new() { "DateRange", "Branch" },
                ColumnNames = new() { "EventTitle", "Category", "EventType", "Venue", "StartDateTime", "Registered", "Capacity", "Attended" }
            },
            new()
            {
                ReportKey = "reading-programs",
                Title = "Reading Programs Progress Report",
                Category = "Events",
                Description = "Active reading programs, enrolled patrons, and completion statistics.",
                SupportedFilters = new() { "Status" },
                ColumnNames = new() { "Title", "GoalType", "StartDate", "EndDate", "EnrolledCount", "Status" }
            },
            new()
            {
                ReportKey = "collection-growth",
                Title = "Collection Growth & Acquisition",
                Category = "Inventory",
                Description = "Catalog additions and volume growth grouped by month.",
                SupportedFilters = new() { "DateRange" },
                ColumnNames = new() { "YearMonth", "TitlesAdded", "CopiesAdded" }
            },
            new()
            {
                ReportKey = "financial-reconciliation",
                Title = "Financial Reconciliation (Fines & Payments)",
                Category = "Finance",
                Description = "Fines assessed, cash/card collections, and fee waivers.",
                SupportedFilters = new() { "DateRange" },
                ColumnNames = new() { "Date", "AssessedAmount", "CollectedAmount", "WaivedAmount" }
            },
            new()
            {
                ReportKey = "acquisition-summary",
                Title = "Procurement & Purchase Orders",
                Category = "Procurement",
                Description = "Purchase orders issued, line items received, and vendor spend.",
                SupportedFilters = new() { "DateRange", "Status" },
                ColumnNames = new() { "OrderNumber", "Vendor", "TotalAmount", "Status", "OrderDate" }
            },
            new()
            {
                ReportKey = "digital-usage",
                Title = "Digital Resources Usage & Downloads",
                Category = "Digital",
                Description = "E-book reads, streaming, and file download events.",
                SupportedFilters = new() { "DateRange" },
                ColumnNames = new() { "Title", "ResourceType", "Format", "AccessCount" }
            }
        };

        return Task.FromResult(Result.Success(catalogue));
    }

    public async Task<Result<ReportResultDto>> GenerateReportAsync(ReportFilterRequest request, CancellationToken ct = default)
    {
        var key = (request.ReportKey ?? string.Empty).Trim().ToLowerInvariant();
        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 25 : request.PageSize;

        var result = new ReportResultDto
        {
            ReportKey = key,
            GeneratedAtUtc = DateTime.UtcNow,
            TenantId = CurrentTenantId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        switch (key)
        {
            case "daily-circulation":
                await BuildDailyCirculationReportAsync(request, result, ct);
                break;
            case "issue-return":
                await BuildIssueReturnReportAsync(request, result, ct);
                break;
            case "overdue-books":
                await BuildOverdueBooksReportAsync(request, result, ct);
                break;
            case "active-loans":
                await BuildActiveLoansReportAsync(request, result, ct);
                break;
            case "reservations":
                await BuildReservationsReportAsync(request, result, ct);
                break;
            case "available-copies":
                await BuildAvailableCopiesReportAsync(request, result, ct);
                break;
            case "lost-damaged":
                await BuildLostDamagedReportAsync(request, result, ct);
                break;
            case "membership-status":
                await BuildMembershipStatusReportAsync(request, result, ct);
                break;
            case "new-members":
                await BuildNewMembersReportAsync(request, result, ct);
                break;
            case "event-participation":
                await BuildEventParticipationReportAsync(request, result, ct);
                break;
            case "reading-programs":
                await BuildReadingProgramsReportAsync(request, result, ct);
                break;
            case "collection-growth":
                await BuildCollectionGrowthReportAsync(request, result, ct);
                break;
            case "financial-reconciliation":
                await BuildFinancialReconciliationReportAsync(request, result, ct);
                break;
            case "acquisition-summary":
                await BuildAcquisitionSummaryReportAsync(request, result, ct);
                break;
            case "digital-usage":
                await BuildDigitalUsageReportAsync(request, result, ct);
                break;
            default:
                return Result.Failure<ReportResultDto>(
                    Error.NotFound("Report.NotFound", $"Report key '{key}' is not recognized in the report catalogue."));
        }

        return Result.Success(result);
    }

    public async Task<Result<ExportReportResultDto>> ExportReportToCsvAsync(ReportFilterRequest request, CancellationToken ct = default)
    {
        var exportRequest = new ReportFilterRequest
        {
            ReportKey = request.ReportKey,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            BranchId = request.BranchId,
            Category = request.Category,
            Status = request.Status,
            SearchTerm = request.SearchTerm,
            PageNumber = 1,
            PageSize = 10000
        };

        var genResult = await GenerateReportAsync(exportRequest, ct);
        if (!genResult.IsSuccess)
        {
            return Result.Failure<ExportReportResultDto>(genResult.Error);
        }

        var report = genResult.Value;
        var dataRows = report.Rows.Select(row =>
            report.Headers.Select(h => row.TryGetValue(h, out var v) ? v : string.Empty));

        var bytes = CsvHelperUtility.WriteCsv(report.Headers, dataRows);
        var fileName = $"{report.ReportKey}_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";

        return Result.Success(new ExportReportResultDto
        {
            FileName = fileName,
            ContentType = "text/csv",
            FileBytes = bytes,
            TotalRowsExported = report.Rows.Count
        });
    }

    private async Task BuildDailyCirculationReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Daily Circulation Summary";
        res.Description = "Daily breakdown of loan issuances, returns, and renewals.";
        res.Headers = new() { "Date", "IssuesCount", "ReturnsCount", "ActiveLoans" };

        var startDate = req.StartDate ?? DateTime.UtcNow.AddDays(-30);
        var endDate = req.EndDate ?? DateTime.UtcNow;

        var loans = await _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.TenantId == CurrentTenantId && l.LoanDateUtc >= startDate && l.LoanDateUtc <= endDate)
            .ToListAsync(ct);

        var grouped = loans
            .GroupBy(l => l.LoanDateUtc.Date)
            .OrderByDescending(g => g.Key)
            .ToList();

        res.TotalRecords = grouped.Count;
        var paged = grouped.Skip((res.PageNumber - 1) * res.PageSize).Take(res.PageSize).ToList();

        res.Rows = paged.Select(g => new Dictionary<string, string>
        {
            ["Date"] = g.Key.ToString("yyyy-MM-dd"),
            ["IssuesCount"] = g.Count().ToString(),
            ["ReturnsCount"] = g.Count(l => l.ReturnDateUtc.HasValue).ToString(),
            ["ActiveLoans"] = g.Count(l => l.Status == "Active" || l.Status == "Overdue").ToString()
        }).ToList();

        res.SummaryMetrics["Total Loans in Range"] = loans.Count.ToString();
        res.SummaryMetrics["Total Returns in Range"] = loans.Count(l => l.ReturnDateUtc.HasValue).ToString();
    }

    private async Task BuildIssueReturnReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Issue & Return Detailed Log";
        res.Description = "Detailed circulation transactions with patron and item attributes.";
        res.Headers = new() { "BookTitle", "Barcode", "MemberName", "MemberNumber", "Status", "IssuedAt", "ReturnedAt" };

        var query = _dbContext.Loans
            .AsNoTracking()
            .Include(l => l.BookCopy)
                .ThenInclude(c => c!.Book)
            .Include(l => l.Member)
            .Where(l => l.TenantId == CurrentTenantId);

        if (req.StartDate.HasValue) query = query.Where(l => l.LoanDateUtc >= req.StartDate.Value);
        if (req.EndDate.HasValue) query = query.Where(l => l.LoanDateUtc <= req.EndDate.Value);
        if (req.BranchId.HasValue && req.BranchId.Value != Guid.Empty) query = query.Where(l => l.BranchId == req.BranchId.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(l => l.LoanDateUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(l => new Dictionary<string, string>
        {
            ["BookTitle"] = l.BookCopy?.Book?.Title ?? "N/A",
            ["Barcode"] = l.BookCopy?.Barcode ?? "N/A",
            ["MemberName"] = l.Member != null ? $"{l.Member.FirstName} {l.Member.LastName}" : "N/A",
            ["MemberNumber"] = l.Member?.MembershipNumber ?? "N/A",
            ["Status"] = l.Status,
            ["IssuedAt"] = l.LoanDateUtc.ToString("yyyy-MM-dd HH:mm"),
            ["ReturnedAt"] = l.ReturnDateUtc?.ToString("yyyy-MM-dd HH:mm") ?? "-"
        }).ToList();
    }

    private async Task BuildOverdueBooksReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Overdue Books & Aging Report";
        res.Description = "Overdue active loans with accrued fine amounts.";
        res.Headers = new() { "BookTitle", "Barcode", "MemberName", "Email", "DueDate", "DaysOverdue", "FineAmount" };

        var now = DateTime.UtcNow;
        var query = _dbContext.Loans
            .AsNoTracking()
            .Include(l => l.BookCopy)
                .ThenInclude(c => c!.Book)
            .Include(l => l.Member)
            .Where(l => l.TenantId == CurrentTenantId && (l.Status == "Active" || l.Status == "Overdue") && l.DueDateUtc < now);

        if (req.BranchId.HasValue && req.BranchId.Value != Guid.Empty) query = query.Where(l => l.BranchId == req.BranchId.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(l => l.DueDateUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(l =>
        {
            var days = Math.Max(1, (int)(now - l.DueDateUtc).TotalDays);
            var fine = days * 0.50m;
            return new Dictionary<string, string>
            {
                ["BookTitle"] = l.BookCopy?.Book?.Title ?? "N/A",
                ["Barcode"] = l.BookCopy?.Barcode ?? "N/A",
                ["MemberName"] = l.Member != null ? $"{l.Member.FirstName} {l.Member.LastName}" : "N/A",
                ["Email"] = l.Member?.Email ?? "N/A",
                ["DueDate"] = l.DueDateUtc.ToString("yyyy-MM-dd"),
                ["DaysOverdue"] = days.ToString(),
                ["FineAmount"] = $"${fine:F2}"
            };
        }).ToList();

        res.SummaryMetrics["Total Overdue Loans"] = res.TotalRecords.ToString();
    }

    private async Task BuildActiveLoansReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Active Loans Inventory";
        res.Description = "All currently borrowed items.";
        res.Headers = new() { "BookTitle", "Barcode", "MemberName", "IssuedDate", "DueDate", "Status" };

        var query = _dbContext.Loans
            .AsNoTracking()
            .Include(l => l.BookCopy)
                .ThenInclude(c => c!.Book)
            .Include(l => l.Member)
            .Where(l => l.TenantId == CurrentTenantId && (l.Status == "Active" || l.Status == "Overdue"));

        if (req.BranchId.HasValue && req.BranchId.Value != Guid.Empty) query = query.Where(l => l.BranchId == req.BranchId.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(l => l.DueDateUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(l => new Dictionary<string, string>
        {
            ["BookTitle"] = l.BookCopy?.Book?.Title ?? "N/A",
            ["Barcode"] = l.BookCopy?.Barcode ?? "N/A",
            ["MemberName"] = l.Member != null ? $"{l.Member.FirstName} {l.Member.LastName}" : "N/A",
            ["IssuedDate"] = l.LoanDateUtc.ToString("yyyy-MM-dd"),
            ["DueDate"] = l.DueDateUtc.ToString("yyyy-MM-dd"),
            ["Status"] = l.Status
        }).ToList();

        res.SummaryMetrics["Total Active Loans"] = res.TotalRecords.ToString();
    }

    private async Task BuildReservationsReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Hold Requests & Queue Report";
        res.Description = "Reservations queue and hold shelf status.";
        res.Headers = new() { "BookTitle", "MemberName", "Status", "QueuePosition", "HoldPlacedDate", "HoldExpiryDate" };

        var query = _dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(req.Status)) query = query.Where(r => r.Status == req.Status);
        if (req.BranchId.HasValue && req.BranchId.Value != Guid.Empty) query = query.Where(r => r.BranchId == req.BranchId.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(r => r.QueuePosition)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(r => new Dictionary<string, string>
        {
            ["BookTitle"] = r.Book?.Title ?? "N/A",
            ["MemberName"] = r.Member != null ? $"{r.Member.FirstName} {r.Member.LastName}" : "N/A",
            ["Status"] = r.Status,
            ["QueuePosition"] = r.QueuePosition.ToString(),
            ["HoldPlacedDate"] = r.ReservedDateUtc.ToString("yyyy-MM-dd"),
            ["HoldExpiryDate"] = r.PickupDeadlineUtc?.ToString("yyyy-MM-dd") ?? "-"
        }).ToList();
    }

    private async Task BuildAvailableCopiesReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Available Copies Report";
        res.Description = "Shelved inventory available for loan.";
        res.Headers = new() { "BookTitle", "Barcode", "AccessionNumber", "Price", "Condition", "Status" };

        var query = _dbContext.BookCopies
            .AsNoTracking()
            .Include(c => c.Book)
            .Where(c => c.TenantId == CurrentTenantId && c.Status == "Available");

        if (req.BranchId.HasValue && req.BranchId.Value != Guid.Empty) query = query.Where(c => c.BranchId == req.BranchId.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(c => c.AccessionNumber)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(c => new Dictionary<string, string>
        {
            ["BookTitle"] = c.Book?.Title ?? "N/A",
            ["Barcode"] = c.Barcode,
            ["AccessionNumber"] = c.AccessionNumber,
            ["Price"] = $"${c.Price:F2}",
            ["Condition"] = c.Condition,
            ["Status"] = c.Status
        }).ToList();

        res.SummaryMetrics["Available Copies"] = res.TotalRecords.ToString();
    }

    private async Task BuildLostDamagedReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Lost, Damaged & Maintenance Copies";
        res.Description = "Inventory requiring repair, replacement, or write-off.";
        res.Headers = new() { "BookTitle", "Barcode", "AccessionNumber", "Status", "Condition", "Price" };

        var query = _dbContext.BookCopies
            .AsNoTracking()
            .Include(c => c.Book)
            .Where(c => c.TenantId == CurrentTenantId && (c.Status == "Lost" || c.Status == "Damaged" || c.Status == "UnderRepair"));

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(c => c.Status)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(c => new Dictionary<string, string>
        {
            ["BookTitle"] = c.Book?.Title ?? "N/A",
            ["Barcode"] = c.Barcode,
            ["AccessionNumber"] = c.AccessionNumber,
            ["Status"] = c.Status,
            ["Condition"] = c.Condition,
            ["Price"] = $"${c.Price:F2}"
        }).ToList();
    }

    private async Task BuildMembershipStatusReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Membership Status & Roster";
        res.Description = "Patron accounts categorized by status.";
        res.Headers = new() { "FullName", "MembershipNumber", "Email", "Status", "JoinedDate" };

        var query = _dbContext.Members
            .AsNoTracking()
            .Where(m => m.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(req.Status)) query = query.Where(m => m.Status == req.Status);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderBy(m => m.LastName)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(m => new Dictionary<string, string>
        {
            ["FullName"] = $"{m.FirstName} {m.LastName}",
            ["MembershipNumber"] = m.MembershipNumber,
            ["Email"] = m.Email,
            ["Status"] = m.Status,
            ["JoinedDate"] = m.CreatedAtUtc.ToString("yyyy-MM-dd")
        }).ToList();
    }

    private async Task BuildNewMembersReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "New Member Registrations";
        res.Description = "Recently enrolled patrons in the selected date window.";
        res.Headers = new() { "FullName", "MembershipNumber", "Email", "JoinedDate" };

        var start = req.StartDate ?? DateTime.UtcNow.AddDays(-30);
        var end = req.EndDate ?? DateTime.UtcNow;

        var query = _dbContext.Members
            .AsNoTracking()
            .Where(m => m.TenantId == CurrentTenantId && m.CreatedAtUtc >= start && m.CreatedAtUtc <= end);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(m => new Dictionary<string, string>
        {
            ["FullName"] = $"{m.FirstName} {m.LastName}",
            ["MembershipNumber"] = m.MembershipNumber,
            ["Email"] = m.Email,
            ["JoinedDate"] = m.CreatedAtUtc.ToString("yyyy-MM-dd")
        }).ToList();
    }

    private async Task BuildEventParticipationReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Event Participation & Attendance";
        res.Description = "Workshop, book club, and event attendee engagement.";
        res.Headers = new() { "EventTitle", "Category", "EventType", "Venue", "StartDateTime", "Registered", "Capacity", "Attended" };

        var query = _dbContext.LibraryEvents
            .AsNoTracking()
            .Where(e => e.TenantId == CurrentTenantId);

        if (req.StartDate.HasValue) query = query.Where(e => e.StartDateTimeUtc >= req.StartDate.Value);
        if (req.EndDate.HasValue) query = query.Where(e => e.StartDateTimeUtc <= req.EndDate.Value);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(e => e.StartDateTimeUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(e => new Dictionary<string, string>
        {
            ["EventTitle"] = e.Title,
            ["Category"] = e.Category,
            ["EventType"] = e.EventType,
            ["Venue"] = e.Venue ?? "Main Hall",
            ["StartDateTime"] = e.StartDateTimeUtc.ToString("yyyy-MM-dd HH:mm"),
            ["Registered"] = e.CurrentRegisteredCount.ToString(),
            ["Capacity"] = e.MaxCapacity.ToString(),
            ["Attended"] = e.CurrentAttendedCount.ToString()
        }).ToList();
    }

    private async Task BuildReadingProgramsReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Reading Programs Progress Report";
        res.Description = "Patron reading challenge enrollment and completion rates.";
        res.Headers = new() { "Title", "GoalType", "StartDate", "EndDate", "EnrolledCount", "Status" };

        var query = _dbContext.ReadingPrograms
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(p => p.StartDateUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(p => new Dictionary<string, string>
        {
            ["Title"] = p.Title,
            ["GoalType"] = p.GoalType,
            ["StartDate"] = p.StartDateUtc.ToString("yyyy-MM-dd"),
            ["EndDate"] = p.EndDateUtc.ToString("yyyy-MM-dd"),
            ["EnrolledCount"] = p.EnrolledMembersCount.ToString(),
            ["Status"] = p.Status
        }).ToList();
    }

    private async Task BuildCollectionGrowthReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Collection Growth & Acquisition";
        res.Description = "Catalog additions and volume additions grouped by month.";
        res.Headers = new() { "YearMonth", "TitlesAdded", "CopiesAdded" };

        var start = req.StartDate ?? DateTime.UtcNow.AddYears(-1);
        var books = await _dbContext.Books
            .AsNoTracking()
            .Where(b => b.TenantId == CurrentTenantId && b.CreatedAtUtc >= start)
            .ToListAsync(ct);

        var copies = await _dbContext.BookCopies
            .AsNoTracking()
            .Where(c => c.TenantId == CurrentTenantId && c.CreatedAtUtc >= start)
            .ToListAsync(ct);

        var grouped = books
            .GroupBy(b => b.CreatedAtUtc.ToString("yyyy-MM"))
            .OrderByDescending(g => g.Key)
            .ToList();

        res.TotalRecords = grouped.Count;
        var paged = grouped.Skip((res.PageNumber - 1) * res.PageSize).Take(res.PageSize).ToList();

        res.Rows = paged.Select(g => new Dictionary<string, string>
        {
            ["YearMonth"] = g.Key,
            ["TitlesAdded"] = g.Count().ToString(),
            ["CopiesAdded"] = copies.Count(c => c.CreatedAtUtc.ToString("yyyy-MM") == g.Key).ToString()
        }).ToList();
    }

    private async Task BuildFinancialReconciliationReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Financial Reconciliation (Fines & Payments)";
        res.Description = "Fine assessments, collections, and waivers.";
        res.Headers = new() { "Date", "AssessedAmount", "CollectedAmount", "WaivedAmount" };

        var start = req.StartDate ?? DateTime.UtcNow.AddDays(-30);
        var end = req.EndDate ?? DateTime.UtcNow;

        var fines = await _dbContext.FineCharges
            .AsNoTracking()
            .Where(f => f.TenantId == CurrentTenantId && f.ChargeDateUtc >= start && f.ChargeDateUtc <= end)
            .ToListAsync(ct);

        var payments = await _dbContext.Payments
            .AsNoTracking()
            .Where(p => p.TenantId == CurrentTenantId && p.PaymentDateUtc >= start && p.PaymentDateUtc <= end)
            .ToListAsync(ct);

        var dates = fines.Select(f => f.ChargeDateUtc.Date)
            .Union(payments.Select(p => p.PaymentDateUtc.Date))
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        res.TotalRecords = dates.Count;
        var paged = dates.Skip((res.PageNumber - 1) * res.PageSize).Take(res.PageSize).ToList();

        res.Rows = paged.Select(d =>
        {
            var assessed = fines.Where(f => f.ChargeDateUtc.Date == d).Sum(f => f.Amount);
            var collected = payments.Where(p => p.PaymentDateUtc.Date == d && p.Status == "Completed").Sum(p => p.Amount);
            var waived = fines.Where(f => f.ChargeDateUtc.Date == d && f.Status == "Waived").Sum(f => f.WaivedAmount);

            return new Dictionary<string, string>
            {
                ["Date"] = d.ToString("yyyy-MM-dd"),
                ["AssessedAmount"] = $"${assessed:F2}",
                ["CollectedAmount"] = $"${collected:F2}",
                ["WaivedAmount"] = $"${waived:F2}"
            };
        }).ToList();

        res.SummaryMetrics["Total Assessed"] = $"${fines.Sum(f => f.Amount):F2}";
        res.SummaryMetrics["Total Collected"] = $"${payments.Where(p => p.Status == "Completed").Sum(p => p.Amount):F2}";
    }

    private async Task BuildAcquisitionSummaryReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Procurement & Purchase Orders";
        res.Description = "Purchase orders issued, items received, and vendor spend.";
        res.Headers = new() { "OrderNumber", "Vendor", "TotalAmount", "Status", "OrderDate" };

        var query = _dbContext.PurchaseOrders
            .AsNoTracking()
            .Include(po => po.Vendor)
            .Where(po => po.TenantId == CurrentTenantId);

        if (!string.IsNullOrWhiteSpace(req.Status)) query = query.Where(po => po.Status == req.Status);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(po => po.OrderDateUtc)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(po => new Dictionary<string, string>
        {
            ["OrderNumber"] = po.OrderNumber,
            ["Vendor"] = po.Vendor?.Name ?? "N/A",
            ["TotalAmount"] = $"${po.TotalAmount:F2}",
            ["Status"] = po.Status,
            ["OrderDate"] = po.OrderDateUtc.ToString("yyyy-MM-dd")
        }).ToList();
    }

    private async Task BuildDigitalUsageReportAsync(ReportFilterRequest req, ReportResultDto res, CancellationToken ct)
    {
        res.Title = "Digital Resources Usage & Downloads";
        res.Description = "Digital library reads, streams, and file download events.";
        res.Headers = new() { "Title", "ResourceType", "Format", "AccessCount" };

        var query = _dbContext.DigitalResources
            .AsNoTracking()
            .Where(d => d.TenantId == CurrentTenantId);

        res.TotalRecords = await query.CountAsync(ct);

        var paged = await query
            .OrderByDescending(d => d.Title)
            .Skip((res.PageNumber - 1) * res.PageSize)
            .Take(res.PageSize)
            .ToListAsync(ct);

        res.Rows = paged.Select(d => new Dictionary<string, string>
        {
            ["Title"] = d.Title,
            ["ResourceType"] = d.ResourceType,
            ["Format"] = d.FileFormat,
            ["AccessCount"] = _dbContext.DigitalAccessLogs.Count(a => a.TenantId == CurrentTenantId && a.DigitalResourceId == d.Id).ToString()
        }).ToList();
    }
}
