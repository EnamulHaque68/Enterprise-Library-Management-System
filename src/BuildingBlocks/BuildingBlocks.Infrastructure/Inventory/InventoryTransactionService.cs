using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public InventoryTransactionService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<Result<PagedList<InventoryTransactionDto>>> GetTransactionsAsync(InventoryTransactionFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<InventoryTransactionDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.InventoryTransactions
            .Include(t => t.BookCopy)
            .ThenInclude(bc => bc!.Book)
            .Include(t => t.SourceBranch)
            .Include(t => t.DestinationBranch)
            .Include(t => t.SourceLocation)
            .Include(t => t.DestinationLocation)
            .AsNoTracking()
            .Where(t => !t.IsDeleted);

        if (request.BookCopyId.HasValue)
            query = query.Where(t => t.BookCopyId == request.BookCopyId.Value);

        if (request.BranchId.HasValue)
            query = query.Where(t => t.SourceBranchId == request.BranchId.Value || t.DestinationBranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.TransactionType))
            query = query.Where(t => t.TransactionType == request.TransactionType);

        if (request.FromDate.HasValue)
            query = query.Where(t => t.TransactionDateUtc >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(t => t.TransactionDateUtc <= request.ToDate.Value);

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(t => t.TransactionDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new InventoryTransactionDto
            {
                Id = t.Id,
                TenantId = t.TenantId,
                BookCopyId = t.BookCopyId,
                AccessionNumber = t.BookCopy != null ? t.BookCopy.AccessionNumber : string.Empty,
                Barcode = t.BookCopy != null ? t.BookCopy.Barcode : string.Empty,
                BookTitle = t.BookCopy != null && t.BookCopy.Book != null ? t.BookCopy.Book.Title : string.Empty,
                TransactionType = t.TransactionType,
                SourceBranchId = t.SourceBranchId,
                SourceBranchName = t.SourceBranch != null ? t.SourceBranch.Name : null,
                DestinationBranchId = t.DestinationBranchId,
                DestinationBranchName = t.DestinationBranch != null ? t.DestinationBranch.Name : null,
                SourceLocationId = t.SourceLocationId,
                SourceLocationName = t.SourceLocation != null ? t.SourceLocation.Name : null,
                DestinationLocationId = t.DestinationLocationId,
                DestinationLocationName = t.DestinationLocation != null ? t.DestinationLocation.Name : null,
                PreviousStatus = t.PreviousStatus,
                NewStatus = t.NewStatus,
                PreviousCondition = t.PreviousCondition,
                NewCondition = t.NewCondition,
                PerformedBy = t.PerformedBy,
                TransactionDateUtc = t.TransactionDateUtc,
                Reason = t.Reason,
                Notes = t.Notes
            })
            .ToListAsync(ct);

        return Result.Success(new PagedList<InventoryTransactionDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<InventoryTransactionDto>> RecordAdjustmentAsync(CreateInventoryAdjustmentRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure<InventoryTransactionDto>(Error.Validation("Reason.Required", "Adjustment reason is required."));

        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .FirstOrDefaultAsync(bc => bc.Id == request.BookCopyId && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<InventoryTransactionDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{request.BookCopyId}' was not found."));

        var oldStatus = copy.Status;
        var oldCondition = copy.Condition;

        if (!string.IsNullOrWhiteSpace(request.NewStatus))
            copy.Status = request.NewStatus.Trim();

        if (!string.IsNullOrWhiteSpace(request.NewCondition))
            copy.Condition = request.NewCondition.Trim();

        var transaction = new InventoryTransaction(copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = string.IsNullOrWhiteSpace(request.AdjustmentType) ? "StockAdjustment" : request.AdjustmentType,
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = copy.LocationId,
            DestinationLocationId = copy.LocationId,
            PreviousStatus = oldStatus,
            NewStatus = copy.Status,
            PreviousCondition = oldCondition,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason,
            Notes = request.Notes
        };

        await _context.InventoryTransactions.AddAsync(transaction, ct);

        if (oldStatus != copy.Status)
        {
            var history = new CopyStatusHistory(copy.TenantId)
            {
                BookCopyId = copy.Id,
                FromStatus = oldStatus,
                ToStatus = copy.Status,
                Reason = request.Reason,
                ChangedBy = _currentUser.UserId?.ToString() ?? "System"
            };
            await _context.CopyStatusHistories.AddAsync(history, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result.Success(new InventoryTransactionDto
        {
            Id = transaction.Id,
            TenantId = transaction.TenantId,
            BookCopyId = copy.Id,
            AccessionNumber = copy.AccessionNumber,
            Barcode = copy.Barcode,
            BookTitle = copy.Book?.Title ?? string.Empty,
            TransactionType = transaction.TransactionType,
            SourceBranchId = copy.BranchId,
            SourceBranchName = copy.Branch?.Name,
            DestinationBranchId = copy.BranchId,
            DestinationBranchName = copy.Branch?.Name,
            SourceLocationId = copy.LocationId,
            SourceLocationName = copy.Location?.Name,
            DestinationLocationId = copy.LocationId,
            DestinationLocationName = copy.Location?.Name,
            PreviousStatus = oldStatus,
            NewStatus = copy.Status,
            PreviousCondition = oldCondition,
            NewCondition = copy.Condition,
            PerformedBy = transaction.PerformedBy,
            TransactionDateUtc = transaction.TransactionDateUtc,
            Reason = transaction.Reason,
            Notes = transaction.Notes
        });
    }

    public async Task<Result<InventorySummaryDto>> GetInventorySummaryAsync(CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<InventorySummaryDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var copies = await _context.BookCopies
            .Include(bc => bc.Branch)
            .AsNoTracking()
            .Where(bc => !bc.IsDeleted)
            .ToListAsync(ct);

        var summary = new InventorySummaryDto
        {
            TotalCopies = copies.Count,
            AvailableCopies = copies.Count(c => c.Status == "Available"),
            IssuedCopies = copies.Count(c => c.Status == "Issued"),
            ReservedCopies = copies.Count(c => c.Status == "Reserved"),
            UnderRepairCopies = copies.Count(c => c.Status == "UnderRepair" || c.Status == "Maintenance"),
            LostCopies = copies.Count(c => c.Status == "Lost"),
            DamagedCopies = copies.Count(c => c.Status == "Damaged"),
            WithdrawnCopies = copies.Count(c => c.Status == "Withdrawn"),
            InTransitCopies = copies.Count(c => c.Status == "InTransit")
        };

        var branches = await _context.Branches
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.Name)
            .ToListAsync(ct);

        foreach (var b in branches)
        {
            var branchCopies = copies.Where(c => c.BranchId == b.Id).ToList();
            summary.BranchSummaries.Add(new BranchInventorySummaryDto
            {
                BranchId = b.Id,
                BranchName = b.Name,
                TotalCopies = branchCopies.Count,
                AvailableCopies = branchCopies.Count(c => c.Status == "Available"),
                IssuedCopies = branchCopies.Count(c => c.Status == "Issued"),
                LostOrDamagedCopies = branchCopies.Count(c => c.Status == "Lost" || c.Status == "Damaged")
            });
        }

        return Result.Success(summary);
    }
}
