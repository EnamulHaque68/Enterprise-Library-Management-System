using System.Text.RegularExpressions;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class BarcodeService : IBarcodeService
{
    private static readonly Regex BarcodeRegex = new(@"^[A-Z0-9\-_]{4,50}$", RegexOptions.Compiled);
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public BarcodeService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public bool IsValidBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return false;

        return BarcodeRegex.IsMatch(barcode.Trim().ToUpperInvariant());
    }

    public async Task<Result<BarcodeDetailsDto>> GetBarcodeDetailsAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result.Failure<BarcodeDetailsDto>(Error.Validation("Barcode.Required", "Barcode is required."));

        var normalized = barcode.Trim().ToUpperInvariant();
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(bc => bc.Barcode == normalized && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BarcodeDetailsDto>(Error.NotFound("Barcode.NotFound", $"Book copy with barcode '{normalized}' was not found."));

        return Result.Success(new BarcodeDetailsDto
        {
            Barcode = copy.Barcode,
            BookCopyId = copy.Id,
            AccessionNumber = copy.AccessionNumber,
            BookId = copy.BookId,
            BookTitle = copy.Book?.Title ?? string.Empty,
            BookISBN = copy.Book?.ISBN13 ?? copy.Book?.ISBN10,
            ClassificationNumber = copy.Book?.ClassificationNumber,
            BranchId = copy.BranchId,
            BranchName = copy.Branch?.Name ?? string.Empty,
            LocationName = copy.Location?.Name,
            Status = copy.Status,
            Condition = copy.Condition
        });
    }

    public async Task<Result<BookCopyDto>> AssignBarcodeAsync(AssignBarcodeRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Barcode))
            return Result.Failure<BookCopyDto>(Error.Validation("Barcode.Required", "Barcode is required."));

        var normalized = request.Barcode.Trim().ToUpperInvariant();
        if (!IsValidBarcode(normalized))
            return Result.Failure<BookCopyDto>(Error.Validation("Barcode.InvalidFormat", "Barcode must be 4-50 alphanumeric characters (hyphens and underscores allowed)."));

        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .FirstOrDefaultAsync(bc => bc.Id == request.BookCopyId && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BookCopyDto>(Error.NotFound("BookCopy.NotFound", $"BookCopy with ID '{request.BookCopyId}' was not found."));

        // Check if barcode is already assigned to another copy in tenant
        var duplicateExists = await _context.BookCopies
            .AnyAsync(bc => bc.Barcode == normalized && bc.Id != request.BookCopyId && !bc.IsDeleted, ct);

        if (duplicateExists)
            return Result.Failure<BookCopyDto>(Error.Conflict("Barcode.Duplicate", $"Barcode '{normalized}' is already assigned to another copy in this tenant."));

        var oldBarcode = copy.Barcode;
        copy.Barcode = normalized;

        var transaction = new InventoryTransaction(copy.TenantId)
        {
            BookCopyId = copy.Id,
            TransactionType = "BarcodeReassigned",
            SourceBranchId = copy.BranchId,
            DestinationBranchId = copy.BranchId,
            SourceLocationId = copy.LocationId,
            DestinationLocationId = copy.LocationId,
            PreviousStatus = copy.Status,
            NewStatus = copy.Status,
            PreviousCondition = copy.Condition,
            NewCondition = copy.Condition,
            PerformedBy = _currentUser.UserId?.ToString() ?? "System",
            Reason = request.Reason ?? $"Barcode reassigned from '{oldBarcode}' to '{normalized}'"
        };
        await _context.InventoryTransactions.AddAsync(transaction, ct);

        await _context.SaveChangesAsync(ct);

        return Result.Success(new BookCopyDto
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
            CreatedAtUtc = copy.CreatedAtUtc
        });
    }

    public async Task<Result<BarcodePrintLabelDto>> GenerateBarcodeLabelAsync(string barcode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result.Failure<BarcodePrintLabelDto>(Error.Validation("Barcode.Required", "Barcode is required."));

        var normalized = barcode.Trim().ToUpperInvariant();
        var copy = await _context.BookCopies
            .Include(bc => bc.Book)
            .ThenInclude(b => b!.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .Include(bc => bc.Branch)
            .AsNoTracking()
            .FirstOrDefaultAsync(bc => bc.Barcode == normalized && !bc.IsDeleted, ct);

        if (copy == null)
            return Result.Failure<BarcodePrintLabelDto>(Error.NotFound("Barcode.NotFound", $"Book copy with barcode '{normalized}' was not found."));

        var authorName = copy.Book?.BookAuthors?.OrderBy(ba => ba.OrderIndex).FirstOrDefault()?.Author?.FullName;

        return Result.Success(new BarcodePrintLabelDto
        {
            Barcode = copy.Barcode,
            AccessionNumber = copy.AccessionNumber,
            BookTitle = copy.Book?.Title ?? string.Empty,
            AuthorName = authorName,
            ClassificationNumber = copy.Book?.ClassificationNumber,
            BranchName = copy.Branch?.Name ?? string.Empty,
            Symbology = "Code128",
            PrintedAtUtc = DateTime.UtcNow
        });
    }
}
