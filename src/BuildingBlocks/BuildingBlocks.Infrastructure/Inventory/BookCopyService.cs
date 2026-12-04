using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class BookCopyService : IBookCopyService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IAccessionService _accessionService;
    private readonly ILogger<BookCopyService> _logger;

    public BookCopyService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IAccessionService accessionService,
        ILogger<BookCopyService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _accessionService = accessionService;
        _logger = logger;
    }

    public async Task<Result<PagedList<BookCopyDto>>> GetPagedAsync(BookCopyFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<BookCopyDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .Where(bc => !bc.IsDeleted);

        if (request.BookId.HasValue)
            query = query.Where(bc => bc.BookId == request.BookId.Value);

        if (request.BranchId.HasValue)
            query = query.Where(bc => bc.BranchId == request.BranchId.Value);

        if (request.LocationId.HasValue)
            query = query.Where(bc => bc.LocationId == request.LocationId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(bc => bc.Status == request.Status);

        if (!string.IsNullOrWhiteSpace(request.Condition))
            query = query.Where(bc => bc.Condition == request.Condition);

        if (!string.IsNullOrWhiteSpace(request.Barcode))
            query = query.Where(bc => bc.Barcode == request.Barcode.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(request.AccessionNumber))
            query = query.Where(bc => bc.AccessionNumber == request.AccessionNumber.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(bc =>
                bc.AccessionNumber.ToLower().Contains(search) ||
                bc.Barcode.ToLower().Contains(search) ||
                (bc.Book != null && (bc.Book.Title.ToLower().Contains(search) ||
                                     (bc.Book.ISBN13 != null && bc.Book.ISBN13.Contains(search)))));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(bc => bc.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(bc => MapToDto(bc))
            .ToListAsync(ct);

        return Result.Success(new PagedList<BookCopyDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<BookCopyDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        return Result.Success(MapToDto(copy));
    }

    public async Task<Result<BookCopyDto>> GetByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result.Failure<BookCopyDto>(Error.Validation("Barcode.Required", "Barcode is required."));

        var normalized = barcode.Trim().ToUpperInvariant();
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(bc => bc.Barcode == normalized && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with Barcode '{normalized}' was not found."));

        return Result.Success(MapToDto(copy));
    }

    public async Task<Result<BookCopyDto>> GetByAccessionNumberAsync(string accessionNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(accessionNumber))
            return Result.Failure<BookCopyDto>(Error.Validation("AccessionNumber.Required", "Accession number is required."));

        var normalized = accessionNumber.Trim().ToUpperInvariant();
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(bc => bc.AccessionNumber == normalized && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with Accession Number '{normalized}' was not found."));

        return Result.Success(MapToDto(copy));
    }

    public async Task<Result<IReadOnlyList<BookCopyDto>>> GetCopiesByBookIdAsync(Guid bookId, CancellationToken ct = default)
    {
        var copies = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .Where(bc => bc.BookId == bookId && !bc.IsDeleted)
            .OrderBy(bc => bc.Branch != null ? bc.Branch.Name : "")
            .ThenBy(bc => bc.AccessionNumber)
            .Select(bc => MapToDto(bc))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<BookCopyDto>>(copies);
    }

    public async Task<Result<BookCopyDto>> CreateAsync(CreateBookCopyRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<BookCopyDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        // Validate Book exists in tenant
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == request.BookId && !b.IsDeleted, ct);
        if (book == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("Book.NotFound", $"Book with ID '{request.BookId}' was not found."));

        // Validate Branch exists in tenant
        var branch = await _context.Branches
            .FirstOrDefaultAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (branch == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        // Validate Location if provided
        if (request.LocationId.HasValue)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == request.LocationId.Value && l.BranchId == request.BranchId && !l.IsDeleted, ct);
            if (location == null)
                return Result.Failure<BookCopyDto>(Error.Validation("Location.Invalid", $"Location '{request.LocationId}' does not belong to branch '{request.BranchId}'."));
        }

        // Generate or validate Accession Number
        string accessionNumber;
        if (!string.IsNullOrWhiteSpace(request.AccessionNumber))
        {
            accessionNumber = request.AccessionNumber.Trim().ToUpperInvariant();
            var exists = await _context.BookCopies.AnyAsync(bc => bc.AccessionNumber == accessionNumber && !bc.IsDeleted, ct);
            if (exists)
                return Result.Failure<BookCopyDto>(Error.Conflict("AccessionNumber.Duplicate", $"Accession Number '{accessionNumber}' already exists for this tenant."));
        }
        else
        {
            var genResult = await _accessionService.GenerateAccessionNumberAsync("ACC", null, ct);
            if (!genResult.IsSuccess)
                return Result.Failure<BookCopyDto>(genResult.Error);
            accessionNumber = genResult.Value;
        }

        // Generate or validate Barcode
        string barcode;
        if (!string.IsNullOrWhiteSpace(request.Barcode))
        {
            barcode = request.Barcode.Trim().ToUpperInvariant();
            var exists = await _context.BookCopies.AnyAsync(bc => bc.Barcode == barcode && !bc.IsDeleted, ct);
            if (exists)
                return Result.Failure<BookCopyDto>(Error.Conflict("Barcode.Duplicate", $"Barcode '{barcode}' already exists for this tenant."));
        }
        else
        {
            barcode = "BC" + DateTime.UtcNow.Ticks.ToString()[^10..];
        }

        var copy = new BookCopy(tenantId.Value)
        {
            BookId = request.BookId,
            BranchId = request.BranchId,
            LocationId = request.LocationId,
            AccessionNumber = accessionNumber,
            Barcode = barcode,
            Status = "Available",
            Condition = string.IsNullOrWhiteSpace(request.Condition) ? "Good" : request.Condition,
            Price = request.Price >= 0 ? request.Price : 0,
            AcquisitionDate = request.AcquisitionDate ?? DateTime.UtcNow,
            AcquisitionSource = request.AcquisitionSource,
            Notes = request.Notes,
            IsActive = true
        };

        await _context.BookCopies.AddAsync(copy, ct);

        // Initial Registration Transaction
        var transaction = new InventoryTransaction(tenantId.Value)
        {
            BookCopyId = copy.Id,
            TransactionType = "InitialRegistration",
            DestinationBranchId = copy.BranchId,
            DestinationLocationId = copy.LocationId,
            NewStatus = copy.Status,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = "Initial copy registration into collection",
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        // Initial Status History
        var history = new CopyStatusHistory(tenantId.Value)
        {
            BookCopyId = copy.Id,
            FromStatus = "New",
            ToStatus = copy.Status,
            Reason = "Initial accessioning",
            ChangedBy = _currentUser.UserId?.ToString() ?? "System"
        };
        await _context.CopyStatusHistories.AddAsync(history, ct);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("BookCopy '{AccessionNumber}' registered successfully for Book '{BookId}' in Branch '{BranchId}'",
            copy.AccessionNumber, copy.BookId, copy.BranchId);

        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<BookCopyDto>> UpdateAsync(Guid id, UpdateBookCopyRequest request, CancellationToken ct = default)
    {
        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        if (request.LocationId.HasValue && request.LocationId.Value != copy.LocationId)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == request.LocationId.Value && l.BranchId == copy.BranchId && !l.IsDeleted, ct);
            if (location == null)
                return Result.Failure<BookCopyDto>(Error.Validation("Location.Invalid", $"Location '{request.LocationId}' does not belong to branch '{copy.BranchId}'."));
            copy.LocationId = request.LocationId.Value;
        }
        else if (!request.LocationId.HasValue)
        {
            copy.LocationId = null;
        }

        if (!string.IsNullOrWhiteSpace(request.Condition))
            copy.Condition = request.Condition;

        copy.Price = request.Price >= 0 ? request.Price : copy.Price;
        copy.AcquisitionSource = request.AcquisitionSource ?? copy.AcquisitionSource;
        copy.Notes = request.Notes ?? copy.Notes;
        copy.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<BookCopyDto>> UpdateStatusAsync(Guid id, UpdateCopyStatusRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Status))
            return Result.Failure<BookCopyDto>(Error.Validation("Status.Required", "New status is required."));

        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        var oldStatus = copy.Status;
        var newStatus = request.Status.Trim();

        if (oldStatus.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
            return await GetByIdAsync(copy.Id, ct);

        // Validate state transitions
        var transitionValid = ValidateStatusTransition(oldStatus, newStatus);
        if (!transitionValid)
        {
            return Result.Failure<BookCopyDto>(Error.Validation("StatusTransition.Invalid",
                $"Invalid status transition from '{oldStatus}' to '{newStatus}'."));
        }

        copy.Status = newStatus;

        var tenantId = copy.TenantId;
        var history = new CopyStatusHistory(tenantId)
        {
            BookCopyId = copy.Id,
            FromStatus = oldStatus,
            ToStatus = newStatus,
            Reason = request.Reason ?? "Status updated",
            ChangedBy = _currentUser.UserId?.ToString() ?? "System"
        };
        await _context.CopyStatusHistories.AddAsync(history, ct);

        var transaction = new InventoryTransaction(tenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "StatusChange",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = copy.LocationId,
            DestinationLocationId = copy.LocationId,
            PreviousStatus = oldStatus,
            NewStatus = newStatus,
            PreviousCondition = copy.Condition,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason,
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<BookCopyDto>> UpdateConditionAsync(Guid id, UpdateCopyConditionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Condition))
            return Result.Failure<BookCopyDto>(Error.Validation("Condition.Required", "New condition is required."));

        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        var oldCondition = copy.Condition;
        var newCondition = request.Condition.Trim();

        copy.Condition = newCondition;

        var transaction = new InventoryTransaction(copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "ConditionChange",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = copy.LocationId,
            DestinationLocationId = copy.LocationId,
            PreviousStatus = copy.Status,
            NewStatus = copy.Status,
            PreviousCondition = oldCondition,
            NewCondition = newCondition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason ?? "Condition evaluation",
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<BookCopyDto>> MoveCopyAsync(Guid id, MoveCopyRequest request, CancellationToken ct = default)
    {
        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        // Validate destination branch
        var destBranch = await _context.Branches
            .FirstOrDefaultAsync(b => b.Id == request.DestinationBranchId && !b.IsDeleted, ct);
        if (destBranch == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("Branch.NotFound", $"Destination branch '{request.DestinationBranchId}' was not found."));

        // Validate destination location if specified
        if (request.DestinationLocationId.HasValue)
        {
            var destLoc = await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == request.DestinationLocationId.Value && l.BranchId == request.DestinationBranchId && !l.IsDeleted, ct);
            if (destLoc == null)
                return Result.Failure<BookCopyDto>(Error.Validation("Location.Invalid", $"Destination location '{request.DestinationLocationId}' does not belong to destination branch."));
        }

        var sourceBranchId = copy.BranchId;
        var sourceLocationId = copy.LocationId;

        copy.BranchId = request.DestinationBranchId;
        copy.LocationId = request.DestinationLocationId;

        var transaction = new InventoryTransaction(copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "LocationTransfer",
            SourceBranchId = sourceBranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = sourceLocationId,
            DestinationLocationId = copy.LocationId,
            PreviousStatus = copy.Status,
            NewStatus = copy.Status,
            PreviousCondition = copy.Condition,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason ?? "Inter-branch or shelf transfer",
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<BookCopyDto>> WithdrawCopyAsync(Guid id, WithdrawCopyRequest request, CancellationToken ct = default)
    {
        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        if (copy.Status == "Issued")
            return Result.Failure<BookCopyDto>(Error.Validation("BookCopy.Issued", "Cannot withdraw a book copy that is currently on loan."));

        var oldStatus = copy.Status;
        copy.Status = "Withdrawn";
        copy.IsActive = false;

        var history = new CopyStatusHistory(copy.TenantId)
        {
            BookCopyId = copy.Id,
            FromStatus = oldStatus,
            ToStatus = "Withdrawn",
            Reason = request.Reason,
            ChangedBy = _currentUser.UserId?.ToString() ?? "System"
        };
        await _context.CopyStatusHistories.AddAsync(history, ct);

        var transaction = new InventoryTransaction(copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "Withdrawal",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = copy.LocationId,
            DestinationLocationId = null,
            PreviousStatus = oldStatus,
            NewStatus = "Withdrawn",
            PreviousCondition = copy.Condition,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason,
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        await _context.SaveChangesAsync(ct);
        return await GetByIdAsync(copy.Id, ct);
    }

    public async Task<Result<IReadOnlyList<CopyStatusHistoryDto>>> GetStatusHistoryAsync(Guid copyId, CancellationToken ct = default)
    {
        var histories = await _context.CopyStatusHistories
            .AsNoTracking()
            .Where(h => h.BookCopyId == copyId && !h.IsDeleted)
            .OrderByDescending(h => h.ChangedAtUtc)
            .Select(h => new CopyStatusHistoryDto
            {
                Id = h.Id,
                BookCopyId = h.BookCopyId,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                Reason = h.Reason,
                ChangedBy = h.ChangedBy,
                ChangedAtUtc = h.ChangedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<CopyStatusHistoryDto>>(histories);
    }

    public async Task<Result<IReadOnlyList<InventoryTransactionDto>>> GetTransactionsAsync(Guid copyId, CancellationToken ct = default)
    {
        var transactions = await _context.InventoryTransactions
            .Include(t => t.SourceBranch)
            .Include(t => t.DestinationBranch)
            .Include(t => t.SourceLocation)
            .Include(t => t.DestinationLocation)
            .Include(t => t.BookCopy)
            .ThenInclude(bc => bc!.Book)
            .AsNoTracking()
            .Where(t => t.BookCopyId == copyId && !t.IsDeleted)
            .OrderByDescending(t => t.TransactionDateUtc)
            .Select(t => new InventoryTransactionDto
            {
                Id = t.Id,
                TenantId = t.TenantId,
                BookCopyId = t.BookCopyId,
                AccessionNumber = t.BookCopy != null ? t.BookCopy.AccessionNumber : "",
                Barcode = t.BookCopy != null ? t.BookCopy.Barcode : "",
                BookTitle = t.BookCopy != null && t.BookCopy.Book != null ? t.BookCopy.Book.Title : "",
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

        return Result.Success<IReadOnlyList<InventoryTransactionDto>>(transactions);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var copy = await _context.BookCopies
            .FirstOrDefaultAsync(bc => bc.Id == id && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{id}' was not found."));

        if (copy.Status == "Issued")
            return Result.Failure(Error.Validation("BookCopy.Issued", "Cannot delete a book copy that is currently on loan."));

        copy.IsDeleted = true;
        copy.DeletedAtUtc = DateTime.UtcNow;
        copy.DeletedBy = _currentUser.UserId?.ToString();

        await _context.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static bool ValidateStatusTransition(string current, string next)
    {
        if (current.Equals(next, StringComparison.OrdinalIgnoreCase))
            return true;

        if (current.Equals("Withdrawn", StringComparison.OrdinalIgnoreCase))
            return false; // Terminal state

        return (current, next) switch
        {
            ("Available", "Issued") => true,
            ("Available", "Reserved") => true,
            ("Available", "UnderRepair") => true,
            ("Available", "Maintenance") => true,
            ("Available", "Lost") => true,
            ("Available", "Damaged") => true,
            ("Available", "Withdrawn") => true,
            ("Available", "InTransit") => true,

            ("Issued", "Available") => true,
            ("Issued", "UnderRepair") => true,
            ("Issued", "Maintenance") => true,
            ("Issued", "Lost") => true,
            ("Issued", "Damaged") => true,

            ("Reserved", "Issued") => true,
            ("Reserved", "Available") => true,
            ("Reserved", "Lost") => true,

            ("UnderRepair", "Available") => true,
            ("UnderRepair", "Damaged") => true,
            ("UnderRepair", "Withdrawn") => true,

            ("Maintenance", "Available") => true,
            ("Maintenance", "Damaged") => true,
            ("Maintenance", "Withdrawn") => true,

            ("Lost", "Available") => true, // Found
            ("Lost", "Withdrawn") => true, // Written off

            ("Damaged", "UnderRepair") => true,
            ("Damaged", "Maintenance") => true,
            ("Damaged", "Withdrawn") => true,

            ("InTransit", "Available") => true,
            ("InTransit", "Lost") => true,

            _ => false
        };
    }

    private static BookCopyDto MapToDto(BookCopy copy)
    {
        return new BookCopyDto
        {
            Id = copy.Id,
            TenantId = copy.TenantId,
            BookId = copy.BookId,
            BookTitle = copy.Book?.Title ?? string.Empty,
            BookISBN = copy.Book?.ISBN13 ?? copy.Book?.ISBN10,
            BookEdition = copy.Book?.Edition,
            ClassificationNumber = copy.Book?.ClassificationNumber,
            BranchId = copy.BranchId,
            BranchName = copy.Branch?.Name ?? string.Empty,
            LocationId = copy.LocationId,
            LocationCode = copy.Location?.Code,
            LocationName = copy.Location?.Name,
            AccessionNumber = copy.AccessionNumber,
            Barcode = copy.Barcode,
            Status = copy.Status,
            Condition = copy.Condition,
            Price = copy.Price,
            AcquisitionDate = copy.AcquisitionDate,
            AcquisitionSource = copy.AcquisitionSource,
            Notes = copy.Notes,
            IsActive = copy.IsActive,
            CreatedAtUtc = copy.CreatedAtUtc,
            UpdatedAtUtc = copy.LastModifiedAtUtc,
            RowVersion = copy.RowVersion
        };
    }
}
