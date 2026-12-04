using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LMS.BuildingBlocks.Infrastructure.Inventory;

public class PhysicalLocationService : IPhysicalLocationService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;

    public PhysicalLocationService(LmsDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<IReadOnlyList<PhysicalLocationDto>>> GetLocationsAsync(PhysicalLocationFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<IReadOnlyList<PhysicalLocationDto>>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var query = _context.Locations
            .Include(l => l.Branch)
            .Include(l => l.Copies.Where(c => !c.IsDeleted))
            .AsNoTracking()
            .Where(l => !l.IsDeleted);

        if (request.BranchId.HasValue)
            query = query.Where(l => l.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Floor))
            query = query.Where(l => l.Floor == request.Floor);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(search) || l.Code.ToLower().Contains(search));
        }

        var locations = await query
            .OrderBy(l => l.Branch != null ? l.Branch.Name : "")
            .ThenBy(l => l.Name)
            .Select(l => new PhysicalLocationDto
            {
                Id = l.Id,
                TenantId = l.TenantId,
                BranchId = l.BranchId,
                BranchName = l.Branch != null ? l.Branch.Name : string.Empty,
                Code = l.Code,
                Name = l.Name,
                Floor = l.Floor,
                Aisle = l.Aisle,
                Room = l.Room,
                CopyCount = l.Copies.Count(c => !c.IsDeleted),
                CreatedAtUtc = l.CreatedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<PhysicalLocationDto>>(locations);
    }

    public async Task<Result<PhysicalLocationDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var l = await _context.Locations
            .Include(loc => loc.Branch)
            .Include(loc => loc.Copies.Where(c => !c.IsDeleted))
            .AsNoTracking()
            .FirstOrDefaultAsync(loc => loc.Id == id && !loc.IsDeleted, ct);

        if (l == null)
            return Result.Failure<PhysicalLocationDto>(Error.NotFound("Location.NotFound", $"Physical Location with ID '{id}' was not found."));

        return Result.Success(new PhysicalLocationDto
        {
            Id = l.Id,
            TenantId = l.TenantId,
            BranchId = l.BranchId,
            BranchName = l.Branch?.Name ?? string.Empty,
            Code = l.Code,
            Name = l.Name,
            Floor = l.Floor,
            Aisle = l.Aisle,
            Room = l.Room,
            CopyCount = l.Copies.Count(c => !c.IsDeleted),
            CreatedAtUtc = l.CreatedAtUtc
        });
    }

    public async Task<Result<PhysicalLocationDto>> CreateLocationAsync(CreatePhysicalLocationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<PhysicalLocationDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<PhysicalLocationDto>(Error.Validation("Code.Required", "Location code is required."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<PhysicalLocationDto>(Error.Validation("Name.Required", "Location name is required."));

        var branch = await _context.Branches
            .FirstOrDefaultAsync(b => b.Id == request.BranchId && !b.IsDeleted, ct);
        if (branch == null)
            return Result.Failure<PhysicalLocationDto>(Error.NotFound("Branch.NotFound", $"Branch with ID '{request.BranchId}' was not found."));

        var code = request.Code.Trim().ToUpperInvariant();
        var exists = await _context.Locations
            .AnyAsync(l => l.BranchId == request.BranchId && l.Code == code && !l.IsDeleted, ct);

        if (exists)
            return Result.Failure<PhysicalLocationDto>(Error.Conflict("Location.DuplicateCode", $"Location code '{code}' already exists in this branch."));

        var location = new Location(tenantId.Value)
        {
            BranchId = request.BranchId,
            Code = code,
            Name = request.Name.Trim(),
            Floor = request.Floor?.Trim(),
            Aisle = request.Aisle?.Trim(),
            Room = request.Room?.Trim()
        };

        await _context.Locations.AddAsync(location, ct);
        await _context.SaveChangesAsync(ct);

        return Result.Success(new PhysicalLocationDto
        {
            Id = location.Id,
            TenantId = location.TenantId,
            BranchId = location.BranchId,
            BranchName = branch.Name,
            Code = location.Code,
            Name = location.Name,
            Floor = location.Floor,
            Aisle = location.Aisle,
            Room = location.Room,
            CopyCount = 0,
            CreatedAtUtc = location.CreatedAtUtc
        });
    }

    public async Task<Result<PhysicalLocationDto>> UpdateLocationAsync(Guid id, UpdatePhysicalLocationRequest request, CancellationToken ct = default)
    {
        var location = await _context.Locations
            .Include(l => l.Branch)
            .Include(l => l.Copies.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, ct);

        if (location == null)
            return Result.Failure<PhysicalLocationDto>(Error.NotFound("Location.NotFound", $"Physical Location with ID '{id}' was not found."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<PhysicalLocationDto>(Error.Validation("Name.Required", "Location name is required."));

        location.Name = request.Name.Trim();
        location.Floor = request.Floor?.Trim();
        location.Aisle = request.Aisle?.Trim();
        location.Room = request.Room?.Trim();

        await _context.SaveChangesAsync(ct);

        return Result.Success(new PhysicalLocationDto
        {
            Id = location.Id,
            TenantId = location.TenantId,
            BranchId = location.BranchId,
            BranchName = location.Branch?.Name ?? string.Empty,
            Code = location.Code,
            Name = location.Name,
            Floor = location.Floor,
            Aisle = location.Aisle,
            Room = location.Room,
            CopyCount = location.Copies.Count(c => !c.IsDeleted),
            CreatedAtUtc = location.CreatedAtUtc
        });
    }

    public async Task<Result<IReadOnlyList<BookCopyDto>>> GetCopiesAtLocationAsync(Guid locationId, CancellationToken ct = default)
    {
        var copies = await _context.BookCopies
            .Include(bc => bc.Book)
            .Include(bc => bc.Branch)
            .Include(bc => bc.Location)
            .AsNoTracking()
            .Where(bc => bc.LocationId == locationId && !bc.IsDeleted)
            .OrderBy(bc => bc.AccessionNumber)
            .Select(bc => new BookCopyDto
            {
                Id = bc.Id,
                TenantId = bc.TenantId,
                BookId = bc.BookId,
                BookTitle = bc.Book != null ? bc.Book.Title : string.Empty,
                BookISBN = bc.Book != null ? (bc.Book.ISBN13 ?? bc.Book.ISBN10) : null,
                ClassificationNumber = bc.Book != null ? bc.Book.ClassificationNumber : null,
                BranchId = bc.BranchId,
                BranchName = bc.Branch != null ? bc.Branch.Name : string.Empty,
                LocationId = bc.LocationId,
                LocationCode = bc.Location != null ? bc.Location.Code : null,
                LocationName = bc.Location != null ? bc.Location.Name : null,
                AccessionNumber = bc.AccessionNumber,
                Barcode = bc.Barcode,
                Status = bc.Status,
                Condition = bc.Condition,
                Price = bc.Price,
                AcquisitionDate = bc.AcquisitionDate,
                AcquisitionSource = bc.AcquisitionSource,
                Notes = bc.Notes,
                IsActive = bc.IsActive,
                CreatedAtUtc = bc.CreatedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<BookCopyDto>>(copies);
    }

    public async Task<Result> DeleteLocationAsync(Guid id, CancellationToken ct = default)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, ct);

        if (location == null)
            return Result.Failure(Error.NotFound("Location.NotFound", $"Physical Location with ID '{id}' was not found."));

        var hasCopies = await _context.BookCopies.AnyAsync(bc => bc.LocationId == id && !bc.IsDeleted, ct);
        if (hasCopies)
            return Result.Failure(Error.Validation("Location.HasCopies", "Cannot delete a location that has physical copies currently assigned to it."));

        location.IsDeleted = true;
        location.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result.Success();
    }
}
