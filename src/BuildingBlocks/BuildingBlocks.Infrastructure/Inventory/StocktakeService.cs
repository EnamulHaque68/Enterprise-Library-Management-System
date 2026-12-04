using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class StocktakeService : IStocktakeService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<StocktakeService> _logger;

    public StocktakeService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<StocktakeService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<StocktakeSessionDto>>> GetStocktakesAsync(StocktakeFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<StocktakeSessionDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.StocktakeSessions
            .Include(s => s.Branch)
            .Include(s => s.Items.Where(i => !i.IsDeleted))
            .AsNoTracking()
            .Where(s => !s.IsDeleted);

        if (request.BranchId.HasValue)
            query = query.Where(s => s.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(s => s.Status == request.Status);

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(s => s.StartedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => MapToSessionDto(s))
            .ToListAsync(ct);

        return Result.Success(new PagedList<StocktakeSessionDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<StocktakeSessionDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var session = await _context.StocktakeSessions
            .Include(s => s.Branch)
            .Include(s => s.Items.Where(i => !i.IsDeleted))
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

        if (session == null)
            return Result.Failure<StocktakeSessionDto>(Error.NotFound("Stocktake.NotFound", $"Stocktake session with ID '{id}' was not found."));

        return Result.Success(MapToSessionDto(session));
    }

    public async Task<Result<StocktakeSessionDto>> CreateStocktakeAsync(CreateStocktakeRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<StocktakeSessionDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (string.IsNullOrWhiteSpace(request.Title))
            return Result.Failure<StocktakeSessionDto>(Error.Validation("Title.Required", "Stocktake session title is required."));

        var branch = await _context.Branches
            .FirstOrDefaultAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (branch == null)
            return Result.Failure<StocktakeSessionDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        var session = new StocktakeSession(tenantId.Value)
        {
            BranchId = request.BranchId,
            Title = request.Title.Trim(),
            StartedAtUtc = DateTime.UtcNow,
            Status = "InProgress",
            ConductedBy = _currentUser.UserId?.ToString() ?? "System",
            Notes = request.Notes
        };

        await _context.StocktakeSessions.AddAsync(session, ct);

        // Snapshot all active copies currently in this branch as expected items
        var expectedCopies = await _context.BookCopies
            .Where(bc => bc.BranchId == request.BranchId && bc.IsActive && !bc.IsDeleted && bc.Status != "Withdrawn")
            .ToListAsync(ct);

        foreach (var copy in expectedCopies)
        {
            var item = new StocktakeItem(tenantId.Value)
            {
                StocktakeSessionId = session.Id,
                BookCopyId = copy.Id,
                ExpectedLocationId = copy.LocationId,
                DiscrepancyStatus = "Missing", // Initially missing until scanned
                ScannedAtUtc = DateTime.UtcNow,
                Notes = "Awaiting scan"
            };
            await _context.StocktakeItems.AddAsync(item, ct);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Stocktake session '{Title}' created for branch '{BranchName}' with {Count} expected copies",
            session.Title, branch.Name, expectedCopies.Count);

        return await GetByIdAsync(session.Id, ct);
    }

    public async Task<Result<StocktakeItemDto>> ScanItemAsync(Guid sessionId, ScanStocktakeItemRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Barcode))
            return Result.Failure<StocktakeItemDto>(Error.Validation("Barcode.Required", "Scanned barcode is required."));

        var session = await _context.StocktakeSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && !s.IsDeleted, ct);

        if (session == null)
            return Result.Failure<StocktakeItemDto>(Error.NotFound("Stocktake.NotFound", $"Stocktake session with ID '{sessionId}' was not found."));

        if (session.Status != "InProgress")
            return Result.Failure<StocktakeItemDto>(Error.Validation("Stocktake.Closed", $"Stocktake session is '{session.Status}' and cannot receive scans."));

        var normalizedBarcode = request.Barcode.Trim().ToUpperInvariant();
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .FirstOrDefaultAsync(bc => bc.Barcode == normalizedBarcode && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<StocktakeItemDto>(Error.NotFound("Barcode.NotFound", $"No book copy with barcode '{normalizedBarcode}' exists in this tenant."));

        // Check if an item already exists in this session
        var item = await _context.StocktakeItems
            .Include(si => si.ExpectedLocation)
            .Include(si => si.FoundLocation)
            .FirstOrDefaultAsync(si => si.StocktakeSessionId == sessionId && si.BookCopyId == copy.Id && !si.IsDeleted, ct);

        if (item != null)
        {
            // Update existing expected item
            item.FoundLocationId = request.CurrentLocationId;
            item.ScannedAtUtc = DateTime.UtcNow;
            item.ScannedBy = _currentUser.UserId?.ToString() ?? "System";
            item.Notes = request.Notes;

            if (item.ExpectedLocationId == request.CurrentLocationId)
            {
                item.DiscrepancyStatus = "Matched";
            }
            else
            {
                item.DiscrepancyStatus = "Misplaced";
            }
        }
        else
        {
            // Copy was not originally expected in this branch's session
            item = new StocktakeItem(copy.TenantId)
            {
                StocktakeSessionId = sessionId,
                BookCopyId = copy.Id,
                ExpectedLocationId = copy.LocationId,
                FoundLocationId = request.CurrentLocationId,
                ScannedAtUtc = DateTime.UtcNow,
                ScannedBy = _currentUser.UserId?.ToString() ?? "System",
                DiscrepancyStatus = "Unexpected",
                Notes = request.Notes ?? "Scanned item was not registered in this branch inventory"
            };
            await _context.StocktakeItems.AddAsync(item, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result.Success(new StocktakeItemDto
        {
            Id = item.Id,
            StocktakeSessionId = item.StocktakeSessionId,
            BookCopyId = copy.Id,
            AccessionNumber = copy.AccessionNumber,
            Barcode = copy.Barcode,
            BookTitle = copy.Book?.Title ?? string.Empty,
            ScannedAtUtc = item.ScannedAtUtc,
            ScannedBy = item.ScannedBy,
            ExpectedLocationId = item.ExpectedLocationId,
            ExpectedLocationName = item.ExpectedLocation?.Name,
            FoundLocationId = item.FoundLocationId,
            FoundLocationName = item.FoundLocation?.Name,
            DiscrepancyStatus = item.DiscrepancyStatus,
            Notes = item.Notes
        });
    }

    public async Task<Result<IReadOnlyList<StocktakeItemDto>>> GetDiscrepanciesAsync(Guid sessionId, CancellationToken ct = default)
    {
        var discrepancies = await _context.StocktakeItems
            .Include(si => si.BookCopy)
            .ThenInclude(bc => bc!.Book)
            .Include(si => si.ExpectedLocation)
            .Include(si => si.FoundLocation)
            .AsNoTracking()
            .Where(si => si.StocktakeSessionId == sessionId && si.DiscrepancyStatus != "Matched" && !si.IsDeleted)
            .OrderBy(si => si.DiscrepancyStatus)
            .ThenBy(si => si.BookCopy != null ? si.BookCopy.AccessionNumber : "")
            .Select(si => new StocktakeItemDto
            {
                Id = si.Id,
                StocktakeSessionId = si.StocktakeSessionId,
                BookCopyId = si.BookCopyId,
                AccessionNumber = si.BookCopy != null ? si.BookCopy.AccessionNumber : string.Empty,
                Barcode = si.BookCopy != null ? si.BookCopy.Barcode : string.Empty,
                BookTitle = si.BookCopy != null && si.BookCopy.Book != null ? si.BookCopy.Book.Title : string.Empty,
                ScannedAtUtc = si.ScannedAtUtc,
                ScannedBy = si.ScannedBy,
                ExpectedLocationId = si.ExpectedLocationId,
                ExpectedLocationName = si.ExpectedLocation != null ? si.ExpectedLocation.Name : null,
                FoundLocationId = si.FoundLocationId,
                FoundLocationName = si.FoundLocation != null ? si.FoundLocation.Name : null,
                DiscrepancyStatus = si.DiscrepancyStatus,
                Notes = si.Notes
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<StocktakeItemDto>>(discrepancies);
    }

    public async Task<Result<StocktakeSessionDto>> FinalizeStocktakeAsync(Guid sessionId, FinalizeStocktakeRequest request, CancellationToken ct = default)
    {
        var session = await _context.StocktakeSessions
            .Include(s => s.Items.Where(i => !i.IsDeleted))
            .ThenInclude(i => i.BookCopy)
            .FirstOrDefaultAsync(s => s.Id == sessionId && !s.IsDeleted, ct);

        if (session == null)
            return Result.Failure<StocktakeSessionDto>(Error.NotFound("Stocktake.NotFound", $"Stocktake session with ID '{sessionId}' was not found."));

        if (session.Status != "InProgress")
            return Result.Failure<StocktakeSessionDto>(Error.Validation("Stocktake.AlreadyFinalized", "Stocktake session is already closed."));

        session.Status = "Completed";
        session.CompletedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Notes))
            session.Notes = (session.Notes != null ? session.Notes + "; " : "") + request.Notes;

        if (request.MarkMissingAsLost)
        {
            var missingItems = session.Items.Where(i => i.DiscrepancyStatus == "Missing" && i.BookCopy != null).ToList();
            foreach (var item in missingItems)
            {
                var copy = item.BookCopy!;
                var oldStatus = copy.Status;
                copy.Status = "Lost";

                var transaction = new InventoryTransaction(copy.TenantId)
                {
                    BookCopyId = copy.Id,
                    TransactionType = "Lost",
                    SourceBranchId = copy.BranchId,
                    DestinationBranchId = copy.BranchId,
                    SourceLocationId = copy.LocationId,
                    DestinationLocationId = copy.LocationId,
                    PreviousStatus = oldStatus,
                    NewStatus = "Lost",
                    PreviousCondition = copy.Condition,
                    NewCondition = copy.Condition,
                    PerformedBy = _currentUser.UserId?.ToString() ?? "System",
                    Reason = $"Marked as Lost during stocktake session '{session.Title}'"
                };
                await _context.InventoryTransactions.AddAsync(transaction, ct);

                var history = new CopyStatusHistory(copy.TenantId)
                {
                    BookCopyId = copy.Id,
                    FromStatus = oldStatus,
                    ToStatus = "Lost",
                    Reason = $"Stocktake '{session.Title}' reconciliation",
                    ChangedBy = _currentUser.UserId?.ToString() ?? "System"
                };
                await _context.CopyStatusHistories.AddAsync(history, ct);
            }
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Stocktake session '{SessionId}' finalized. MarkMissingAsLost={MarkLost}", sessionId, request.MarkMissingAsLost);
        return await GetByIdAsync(session.Id, ct);
    }

    private static StocktakeSessionDto MapToSessionDto(StocktakeSession s)
    {
        var items = s.Items.ToList();
        return new StocktakeSessionDto
        {
            Id = s.Id,
            TenantId = s.TenantId,
            BranchId = s.BranchId,
            BranchName = s.Branch?.Name ?? string.Empty,
            Title = s.Title,
            StartedAtUtc = s.StartedAtUtc,
            CompletedAtUtc = s.CompletedAtUtc,
            Status = s.Status,
            ConductedBy = s.ConductedBy,
            Notes = s.Notes,
            TotalExpected = items.Count(i => i.DiscrepancyStatus != "Unexpected"),
            TotalScanned = items.Count(i => i.DiscrepancyStatus != "Missing"),
            MatchedCount = items.Count(i => i.DiscrepancyStatus == "Matched"),
            MisplacedCount = items.Count(i => i.DiscrepancyStatus == "Misplaced"),
            MissingCount = items.Count(i => i.DiscrepancyStatus == "Missing"),
            UnexpectedCount = items.Count(i => i.DiscrepancyStatus == "Unexpected")
        };
    }
}
