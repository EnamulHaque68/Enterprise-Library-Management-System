using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Organization;

public class LibraryService : ILibraryService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<LibraryService> _logger;

    public LibraryService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<LibraryService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<LibraryDto>>> GetLibrariesAsync(LibraryFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Libraries
            .AsNoTracking()
            .Include(l => l.Institution)
            .Include(l => l.Branches)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(l => l.TenantId == _tenantContext.TenantId);
        }

        if (request.InstitutionId.HasValue)
        {
            query = query.Where(l => l.InstitutionId == request.InstitutionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(l =>
                l.Name.ToLower().Contains(term) ||
                l.Code.ToLower().Contains(term) ||
                (l.Description != null && l.Description.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            query = query.Where(l => l.Type == request.Type);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(l => l.Status == request.Status);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(l => l.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var libraries = await query
            .OrderBy(l => l.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = libraries.Select(l => new LibraryDto
        {
            Id = l.Id,
            TenantId = l.TenantId,
            InstitutionId = l.InstitutionId,
            InstitutionName = l.Institution?.Name ?? string.Empty,
            Code = l.Code,
            Name = l.Name,
            Type = l.Type,
            Description = l.Description,
            Address = l.Address,
            Email = l.Email,
            PhoneNumber = l.PhoneNumber,
            Status = l.Status,
            IsActive = l.IsActive,
            CreatedAtUtc = l.CreatedAtUtc,
            BranchCount = l.Branches.Count
        }).ToList();

        return Result.Success(new PagedList<LibraryDto>(dtos, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<LibraryDto>> GetLibraryByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = _context.Libraries
            .AsNoTracking()
            .Include(l => l.Institution)
            .Include(l => l.Branches)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(l => l.TenantId == _tenantContext.TenantId);
        }

        var library = await query.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (library == null)
        {
            return Result.Failure<LibraryDto>(Error.NotFound("Library.NotFound", "Library not found or access denied."));
        }

        var dto = new LibraryDto
        {
            Id = library.Id,
            TenantId = library.TenantId,
            InstitutionId = library.InstitutionId,
            InstitutionName = library.Institution?.Name ?? string.Empty,
            Code = library.Code,
            Name = library.Name,
            Type = library.Type,
            Description = library.Description,
            Address = library.Address,
            Email = library.Email,
            PhoneNumber = library.PhoneNumber,
            Status = library.Status,
            IsActive = library.IsActive,
            CreatedAtUtc = library.CreatedAtUtc,
            BranchCount = library.Branches.Count
        };

        return Result.Success(dto);
    }

    public async Task<Result<LibraryDto>> CreateLibraryAsync(CreateLibraryRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<LibraryDto>(Error.Validation("Library.CodeRequired", "Library code is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<LibraryDto>(Error.Validation("Library.NameRequired", "Library name is required."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;

        // Verify parent institution exists in the same tenant
        var institution = await _context.Institutions.FirstOrDefaultAsync(i => i.Id == request.InstitutionId, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<LibraryDto>(Error.NotFound("Institution.NotFound", "Parent institution not found."));
        }

        if (!_tenantContext.IsBypassEnabled && institution.TenantId != tenantId)
        {
            return Result.Failure<LibraryDto>(Error.Forbidden("Institution.CrossTenantAccess", "Cannot create a library under an institution from another tenant."));
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var exists = await _context.Libraries
            .AnyAsync(l => l.TenantId == tenantId && l.InstitutionId == request.InstitutionId && l.Code.ToUpper() == normalizedCode, cancellationToken);
        if (exists)
        {
            return Result.Failure<LibraryDto>(Error.Conflict("Library.CodeExists", $"A library with code '{normalizedCode}' already exists under this institution."));
        }

        var library = new Library(tenantId)
        {
            InstitutionId = request.InstitutionId,
            Code = normalizedCode,
            Name = request.Name.Trim(),
            Type = string.IsNullOrWhiteSpace(request.Type) ? "Central" : request.Type.Trim(),
            Description = request.Description?.Trim(),
            Address = request.Address?.Trim(),
            Email = request.Email?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Status = "Active",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _currentUser.Username
        };

        await _context.Libraries.AddAsync(library, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Library created: {Name} (Code: {Code}, InstitutionId: {InstitutionId})", library.Name, library.Code, library.InstitutionId);

        return await GetLibraryByIdAsync(library.Id, cancellationToken);
    }

    public async Task<Result<LibraryDto>> UpdateLibraryAsync(Guid id, UpdateLibraryRequest request, CancellationToken cancellationToken = default)
    {
        var library = await _context.Libraries.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (library == null)
        {
            return Result.Failure<LibraryDto>(Error.NotFound("Library.NotFound", "Library not found."));
        }

        if (!_tenantContext.IsBypassEnabled && library.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<LibraryDto>(Error.Forbidden("Library.CrossTenantAccess", "Access denied."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<LibraryDto>(Error.Validation("Library.NameRequired", "Library name is required."));
        }

        library.Name = request.Name.Trim();
        library.Type = string.IsNullOrWhiteSpace(request.Type) ? library.Type : request.Type.Trim();
        library.Description = request.Description?.Trim();
        library.Address = request.Address?.Trim();
        library.Email = request.Email?.Trim();
        library.PhoneNumber = request.PhoneNumber?.Trim();
        library.LastModifiedAtUtc = DateTime.UtcNow;
        library.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetLibraryByIdAsync(library.Id, cancellationToken);
    }

    public async Task<Result<bool>> UpdateLibraryStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        var library = await _context.Libraries.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (library == null)
        {
            return Result.Failure<bool>(Error.NotFound("Library.NotFound", "Library not found."));
        }

        if (!_tenantContext.IsBypassEnabled && library.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Library.CrossTenantAccess", "Access denied."));
        }

        var validStatuses = new[] { "Active", "Inactive", "Suspended" };
        if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Failure<bool>(Error.Validation("Library.InvalidStatus", $"Status must be one of: {string.Join(", ", validStatuses)}"));
        }

        library.Status = status;
        library.IsActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
        library.LastModifiedAtUtc = DateTime.UtcNow;
        library.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Library status updated: ID {Id}, Status: {Status}", library.Id, status);

        return Result.Success(true);
    }

    public async Task<Result<bool>> DeleteLibraryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var library = await _context.Libraries.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (library == null)
        {
            return Result.Failure<bool>(Error.NotFound("Library.NotFound", "Library not found."));
        }

        if (!_tenantContext.IsBypassEnabled && library.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Library.CrossTenantAccess", "Access denied."));
        }

        var hasBranches = await _context.Branches.AnyAsync(b => b.LibraryId == id, cancellationToken);
        if (hasBranches)
        {
            return Result.Failure<bool>(Error.Conflict("Library.HasDependentBranches", "Cannot delete a library that contains active branches. Remove branches first."));
        }

        library.IsDeleted = true;
        library.DeletedAtUtc = DateTime.UtcNow;
        library.DeletedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Library deleted: {Name} (ID: {Id})", library.Name, library.Id);

        return Result.Success(true);
    }

    public async Task<Result<IReadOnlyCollection<BranchDto>>> GetLibraryBranchesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var library = await _context.Libraries
            .Include(l => l.Institution)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (library == null)
        {
            return Result.Failure<IReadOnlyCollection<BranchDto>>(Error.NotFound("Library.NotFound", "Library not found."));
        }

        if (!_tenantContext.IsBypassEnabled && library.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<IReadOnlyCollection<BranchDto>>(Error.Forbidden("Library.CrossTenantAccess", "Access denied."));
        }

        var branches = await _context.Branches
            .AsNoTracking()
            .Where(b => b.LibraryId == id)
            .Include(b => b.OperatingHours)
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);

        var dtos = branches.Select(b => new BranchDto
        {
            Id = b.Id,
            TenantId = b.TenantId,
            InstitutionId = b.InstitutionId,
            InstitutionName = library.Institution?.Name ?? string.Empty,
            LibraryId = b.LibraryId,
            LibraryName = library.Name,
            Code = b.Code,
            Name = b.Name,
            Address = b.Address,
            PhoneNumber = b.PhoneNumber,
            Email = b.Email,
            IsMainBranch = b.IsMainBranch,
            Status = b.Status,
            IsActive = b.IsActive,
            CreatedAtUtc = b.CreatedAtUtc,
            OperatingHours = b.OperatingHours.Select(o => new OperatingHourDto
            {
                Id = o.Id,
                BranchId = o.BranchId,
                DayOfWeek = o.DayOfWeek,
                OpenTime = o.OpenTime,
                CloseTime = o.CloseTime,
                IsClosed = o.IsClosed,
                SpecialNotes = o.SpecialNotes
            }).OrderBy(o => o.DayOfWeek).ToList()
        }).ToList();

        return Result.Success<IReadOnlyCollection<BranchDto>>(dtos);
    }
}
