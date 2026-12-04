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

public class InstitutionService : IInstitutionService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<InstitutionService> _logger;

    public InstitutionService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<InstitutionService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<InstitutionDto>>> GetInstitutionsAsync(InstitutionFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Institutions
            .AsNoTracking()
            .Include(i => i.Libraries)
            .ThenInclude(l => l.Branches)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(i => i.TenantId == _tenantContext.TenantId);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(i =>
                i.Name.ToLower().Contains(term) ||
                i.Code.ToLower().Contains(term) ||
                (i.City != null && i.City.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            query = query.Where(i => i.Type == request.Type);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(i => i.Status == request.Status);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(i => i.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var institutions = await query
            .OrderBy(i => i.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = institutions.Select(i => new InstitutionDto
        {
            Id = i.Id,
            TenantId = i.TenantId,
            Code = i.Code,
            Name = i.Name,
            Type = i.Type,
            Description = i.Description,
            Website = i.Website,
            Address = i.Address,
            City = i.City,
            StateOrProvince = i.StateOrProvince,
            PostalCode = i.PostalCode,
            Country = i.Country,
            ContactEmail = i.ContactEmail,
            PhoneNumber = i.PhoneNumber,
            LogoUrl = i.LogoUrl,
            Status = i.Status,
            IsActive = i.IsActive,
            CreatedAtUtc = i.CreatedAtUtc,
            LibraryCount = i.Libraries.Count,
            BranchCount = i.Libraries.SelectMany(l => l.Branches).Count()
        }).ToList();

        return Result.Success(new PagedList<InstitutionDto>(dtos, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<InstitutionDto>> GetInstitutionByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = _context.Institutions
            .AsNoTracking()
            .Include(i => i.Libraries)
            .ThenInclude(l => l.Branches)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(i => i.TenantId == _tenantContext.TenantId);
        }

        var institution = await query.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<InstitutionDto>(Error.NotFound("Institution.NotFound", "Institution not found or access denied."));
        }

        var dto = new InstitutionDto
        {
            Id = institution.Id,
            TenantId = institution.TenantId,
            Code = institution.Code,
            Name = institution.Name,
            Type = institution.Type,
            Description = institution.Description,
            Website = institution.Website,
            Address = institution.Address,
            City = institution.City,
            StateOrProvince = institution.StateOrProvince,
            PostalCode = institution.PostalCode,
            Country = institution.Country,
            ContactEmail = institution.ContactEmail,
            PhoneNumber = institution.PhoneNumber,
            LogoUrl = institution.LogoUrl,
            Status = institution.Status,
            IsActive = institution.IsActive,
            CreatedAtUtc = institution.CreatedAtUtc,
            LibraryCount = institution.Libraries.Count,
            BranchCount = institution.Libraries.SelectMany(l => l.Branches).Count()
        };

        return Result.Success(dto);
    }

    public async Task<Result<InstitutionDto>> CreateInstitutionAsync(CreateInstitutionRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<InstitutionDto>(Error.Validation("Institution.CodeRequired", "Institution code is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<InstitutionDto>(Error.Validation("Institution.NameRequired", "Institution name is required."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var exists = await _context.Institutions
            .AnyAsync(i => i.TenantId == tenantId && i.Code.ToUpper() == normalizedCode, cancellationToken);
        if (exists)
        {
            return Result.Failure<InstitutionDto>(Error.Conflict("Institution.CodeExists", $"An institution with code '{normalizedCode}' already exists in this tenant."));
        }

        var institution = new Institution(tenantId)
        {
            Code = normalizedCode,
            Name = request.Name.Trim(),
            Type = string.IsNullOrWhiteSpace(request.Type) ? "University" : request.Type.Trim(),
            Description = request.Description?.Trim(),
            Website = request.Website?.Trim(),
            Address = request.Address?.Trim(),
            City = request.City?.Trim(),
            StateOrProvince = request.StateOrProvince?.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            Country = request.Country?.Trim(),
            ContactEmail = request.ContactEmail?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            LogoUrl = request.LogoUrl?.Trim(),
            Status = "Active",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _currentUser.Username
        };

        await _context.Institutions.AddAsync(institution, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Institution created: {Name} (Code: {Code}, TenantId: {TenantId})", institution.Name, institution.Code, institution.TenantId);

        return await GetInstitutionByIdAsync(institution.Id, cancellationToken);
    }

    public async Task<Result<InstitutionDto>> UpdateInstitutionAsync(Guid id, UpdateInstitutionRequest request, CancellationToken cancellationToken = default)
    {
        var institution = await _context.Institutions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<InstitutionDto>(Error.NotFound("Institution.NotFound", "Institution not found."));
        }

        if (!_tenantContext.IsBypassEnabled && institution.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<InstitutionDto>(Error.Forbidden("Institution.CrossTenantAccess", "Access denied."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<InstitutionDto>(Error.Validation("Institution.NameRequired", "Institution name is required."));
        }

        institution.Name = request.Name.Trim();
        institution.Type = string.IsNullOrWhiteSpace(request.Type) ? institution.Type : request.Type.Trim();
        institution.Description = request.Description?.Trim();
        institution.Website = request.Website?.Trim();
        institution.Address = request.Address?.Trim();
        institution.City = request.City?.Trim();
        institution.StateOrProvince = request.StateOrProvince?.Trim();
        institution.PostalCode = request.PostalCode?.Trim();
        institution.Country = request.Country?.Trim();
        institution.ContactEmail = request.ContactEmail?.Trim();
        institution.PhoneNumber = request.PhoneNumber?.Trim();
        institution.LogoUrl = request.LogoUrl?.Trim();
        institution.LastModifiedAtUtc = DateTime.UtcNow;
        institution.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetInstitutionByIdAsync(institution.Id, cancellationToken);
    }

    public async Task<Result<bool>> UpdateInstitutionStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        var institution = await _context.Institutions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<bool>(Error.NotFound("Institution.NotFound", "Institution not found."));
        }

        if (!_tenantContext.IsBypassEnabled && institution.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Institution.CrossTenantAccess", "Access denied."));
        }

        var validStatuses = new[] { "Active", "Inactive", "Suspended" };
        if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Failure<bool>(Error.Validation("Institution.InvalidStatus", $"Status must be one of: {string.Join(", ", validStatuses)}"));
        }

        institution.Status = status;
        institution.IsActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
        institution.LastModifiedAtUtc = DateTime.UtcNow;
        institution.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Institution status updated: ID {Id}, Status: {Status}", institution.Id, status);

        return Result.Success(true);
    }

    public async Task<Result<bool>> DeleteInstitutionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var institution = await _context.Institutions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<bool>(Error.NotFound("Institution.NotFound", "Institution not found."));
        }

        if (!_tenantContext.IsBypassEnabled && institution.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Institution.CrossTenantAccess", "Access denied."));
        }

        // Prevent deletion if dependent libraries exist
        var hasLibraries = await _context.Libraries.AnyAsync(l => l.InstitutionId == id, cancellationToken);
        if (hasLibraries)
        {
            return Result.Failure<bool>(Error.Conflict("Institution.HasDependentLibraries", "Cannot delete an institution that contains libraries. Reassign or remove libraries first."));
        }

        institution.IsDeleted = true;
        institution.DeletedAtUtc = DateTime.UtcNow;
        institution.DeletedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Institution deleted: {Name} (ID: {Id})", institution.Name, institution.Id);

        return Result.Success(true);
    }

    public async Task<Result<IReadOnlyCollection<LibraryDto>>> GetInstitutionLibrariesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var institution = await _context.Institutions.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (institution == null)
        {
            return Result.Failure<IReadOnlyCollection<LibraryDto>>(Error.NotFound("Institution.NotFound", "Institution not found."));
        }

        if (!_tenantContext.IsBypassEnabled && institution.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<IReadOnlyCollection<LibraryDto>>(Error.Forbidden("Institution.CrossTenantAccess", "Access denied."));
        }

        var libraries = await _context.Libraries
            .AsNoTracking()
            .Where(l => l.InstitutionId == id)
            .Include(l => l.Branches)
            .OrderBy(l => l.Name)
            .ToListAsync(cancellationToken);

        var dtos = libraries.Select(l => new LibraryDto
        {
            Id = l.Id,
            TenantId = l.TenantId,
            InstitutionId = l.InstitutionId,
            InstitutionName = institution.Name,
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

        return Result.Success<IReadOnlyCollection<LibraryDto>>(dtos);
    }
}
