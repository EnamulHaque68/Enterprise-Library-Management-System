using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class AccessionService : IAccessionService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AccessionService> _logger;

    public AccessionService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<AccessionService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<AccessionRecordDto>>> GetPagedAccessionsAsync(AccessionFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PagedList<AccessionRecordDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .Where(bc => !bc.IsDeleted);

        if (request.BranchId.HasValue)
            query = query.Where(bc => bc.BranchId == request.BranchId.Value);

        if (request.Year.HasValue)
            query = query.Where(bc => bc.AcquisitionDate.Year == request.Year.Value);

        if (!string.IsNullOrWhiteSpace(request.Prefix))
            query = query.Where(bc => bc.AccessionNumber.StartsWith(request.Prefix.Trim().ToUpperInvariant()));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(bc =>
                bc.AccessionNumber.ToLower().Contains(search) ||
                bc.Barcode.ToLower().Contains(search) ||
                (bc.Book != null && bc.Book.Title.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(bc => bc.AcquisitionDate)
            .ThenByDescending(bc => bc.AccessionNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(bc => new AccessionRecordDto
            {
                BookCopyId = bc.Id,
                AccessionNumber = bc.AccessionNumber,
                Barcode = bc.Barcode,
                BookId = bc.BookId,
                BookTitle = bc.Book != null ? bc.Book.Title : string.Empty,
                BookISBN = bc.Book != null ? (bc.Book.ISBN13 ?? bc.Book.ISBN10) : null,
                BranchId = bc.BranchId,
                BranchName = bc.Branch != null ? bc.Branch.Name : string.Empty,
                LocationId = bc.LocationId,
                LocationName = bc.Location != null ? bc.Location.Name : null,
                Status = bc.Status,
                Condition = bc.Condition,
                Price = bc.Price,
                AcquisitionDate = bc.AcquisitionDate,
                AcquisitionSource = bc.AcquisitionSource,
                RegisteredAtUtc = bc.CreatedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success(new PagedList<AccessionRecordDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<AccessionRecordDto>> GetAccessionByNumberAsync(string accessionNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(accessionNumber))
            return Result.Failure<AccessionRecordDto>(Error.Validation("AccessionNumber.Required", "Accession number is required."));

        var normalized = accessionNumber.Trim().ToUpperInvariant();
        var bc = await _context.BookCopies
            .Include(c => c.Book)
            .Include(c => c.Branch)
            .Include(c => c.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.AccessionNumber == normalized && !c.IsDeleted, ct);

        if (bc == null)
            return Result.Failure<AccessionRecordDto>(Error.NotFound("Accession.NotFound", $"Accession record '{normalized}' was not found."));

        return Result.Success(new AccessionRecordDto
        {
            BookCopyId = bc.Id,
            AccessionNumber = bc.AccessionNumber,
            Barcode = bc.Barcode,
            BookId = bc.BookId,
            BookTitle = bc.Book != null ? bc.Book.Title : string.Empty,
            BookISBN = bc.Book != null ? (bc.Book.ISBN13 ?? bc.Book.ISBN10) : null,
            BranchId = bc.BranchId,
            BranchName = bc.Branch != null ? bc.Branch.Name : string.Empty,
            LocationId = bc.LocationId,
            LocationName = bc.Location != null ? bc.Location.Name : null,
            Status = bc.Status,
            Condition = bc.Condition,
            Price = bc.Price,
            AcquisitionDate = bc.AcquisitionDate,
            AcquisitionSource = bc.AcquisitionSource,
            RegisteredAtUtc = bc.CreatedAtUtc
        });
    }

    public async Task<Result<string>> GenerateAccessionNumberAsync(string prefix = "ACC", int? year = null, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<string>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var pfx = string.IsNullOrWhiteSpace(prefix) ? "ACC" : prefix.Trim().ToUpperInvariant();
        var yr = year ?? DateTime.UtcNow.Year;

        const int maxRetries = 3;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var sequence = await _context.AccessionSequences
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId.Value && s.Prefix == pfx && s.Year == yr, ct);

                if (sequence == null)
                {
                    sequence = new AccessionSequence(tenantId.Value)
                    {
                        Prefix = pfx,
                        Year = yr,
                        LastNumber = 1
                    };
                    await _context.AccessionSequences.AddAsync(sequence, ct);
                }
                else
                {
                    sequence.LastNumber++;
                }

                await _context.SaveChangesAsync(ct);
                var formatted = $"{pfx}-{yr}-{sequence.LastNumber:D5}";
                return Result.Success(formatted);
            }
            catch (DbUpdateConcurrencyException) when (attempt < maxRetries)
            {
                _logger.LogWarning("Concurrency collision generating accession number for prefix '{Prefix}' year '{Year}'. Retrying attempt {Attempt}...", pfx, yr, attempt);
                await Task.Delay(50 * attempt, ct);
            }
        }

        // Fallback fallback if high contention: timestamp based
        var fallback = $"{pfx}-{yr}-{DateTime.UtcNow.Ticks % 100000:D5}";
        return Result.Success(fallback);
    }

    public async Task<Result<BookCopyDto>> RegisterAccessionAsync(RegisterAccessionRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<BookCopyDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == request.BookId && !b.IsDeleted, ct);
        if (book == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("Book.NotFound", $"Book with ID '{request.BookId}' was not found."));

        var branch = await _context.Branches
            .FirstOrDefaultAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (branch == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        if (request.LocationId.HasValue)
        {
            var locExists = await _context.Locations
                .AnyAsync(l => l.Id == request.LocationId.Value && l.BranchId == request.BranchId && !l.IsDeleted, ct);
            if (!locExists)
                return Result.Failure<BookCopyDto>(Error.Validation("Location.Invalid", $"Location '{request.LocationId}' does not belong to branch '{request.BranchId}'."));
        }

        string accessionNumber;
        if (!string.IsNullOrWhiteSpace(request.CustomAccessionNumber))
        {
            accessionNumber = request.CustomAccessionNumber.Trim().ToUpperInvariant();
            var exists = await _context.BookCopies.AnyAsync(bc => bc.AccessionNumber == accessionNumber && !bc.IsDeleted, ct);
            if (exists)
                return Result.Failure<BookCopyDto>(Error.Conflict("AccessionNumber.Duplicate", $"Accession Number '{accessionNumber}' already exists."));
        }
        else
        {
            var genRes = await GenerateAccessionNumberAsync("ACC", null, ct);
            if (!genRes.IsSuccess)
                return Result.Failure<BookCopyDto>(genRes.Error);
            accessionNumber = genRes.Value;
        }

        string barcode;
        if (!string.IsNullOrWhiteSpace(request.CustomBarcode))
        {
            barcode = request.CustomBarcode.Trim().ToUpperInvariant();
            var exists = await _context.BookCopies.AnyAsync(bc => bc.Barcode == barcode && !bc.IsDeleted, ct);
            if (exists)
                return Result.Failure<BookCopyDto>(Error.Conflict("Barcode.Duplicate", $"Barcode '{barcode}' already exists."));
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
            AcquisitionDate = DateTime.UtcNow,
            AcquisitionSource = request.AcquisitionSource ?? "Accession Registration",
            Notes = request.Notes,
            IsActive = true
        };

        await _context.BookCopies.AddAsync(copy, ct);

        var transaction = new InventoryTransaction(tenantId.Value)
        {
            BookCopyId = copy.Id,
            TransactionType = "InitialRegistration",
            DestinationBranchId = copy.BranchId,
            DestinationLocationId = copy.LocationId,
            NewStatus = copy.Status,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = "Accession registration into collection",
            Notes = request.Notes
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        var history = new CopyStatusHistory(tenantId.Value)
        {
            BookCopyId = copy.Id,
            FromStatus = "New",
            ToStatus = copy.Status,
            Reason = "Accession registration",
            ChangedBy = _currentUser.UserId?.ToString() ?? "System"
        };
        await _context.CopyStatusHistories.AddAsync(history, ct);

        await _context.SaveChangesAsync(ct);

        return Result.Success(new BookCopyDto
        {
            Id = copy.Id,
            TenantId = copy.TenantId,
            BookId = copy.BookId,
            BookTitle = book.Title,
            BookISBN = book.ISBN13 ?? book.ISBN10,
            BookEdition = book.Edition,
            ClassificationNumber = book.ClassificationNumber,
            BranchId = copy.BranchId,
            BranchName = branch.Name,
            LocationId = copy.LocationId,
            AccessionNumber = copy.AccessionNumber,
            Barcode = copy.Barcode,
            Status = copy.Status,
            Condition = copy.Condition,
            Price = copy.Price,
            AcquisitionDate = copy.AcquisitionDate,
            AcquisitionSource = copy.AcquisitionSource,
            Notes = copy.Notes,
            IsActive = copy.IsActive,
            CreatedAtUtc = copy.CreatedAtUtc
        });
    }
}
