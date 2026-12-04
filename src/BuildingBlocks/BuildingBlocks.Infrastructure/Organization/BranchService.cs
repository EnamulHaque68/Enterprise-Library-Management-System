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

public class BranchService : IBranchService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<BranchService> _logger;

    public BranchService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<BranchService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<PagedList<BranchDto>>> GetBranchesAsync(BranchFilterRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Branches
            .AsNoTracking()
            .Include(b => b.Library)
            .Include(b => b.Institution)
            .Include(b => b.OperatingHours)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(b => b.TenantId == _tenantContext.TenantId);
        }

        if (request.InstitutionId.HasValue)
        {
            query = query.Where(b => b.InstitutionId == request.InstitutionId.Value);
        }

        if (request.LibraryId.HasValue)
        {
            query = query.Where(b => b.LibraryId == request.LibraryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.Name.ToLower().Contains(term) ||
                b.Code.ToLower().Contains(term) ||
                (b.Address != null && b.Address.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(b => b.Status == request.Status);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(b => b.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var branches = await query
            .OrderBy(b => b.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = branches.Select(b => new BranchDto
        {
            Id = b.Id,
            TenantId = b.TenantId,
            InstitutionId = b.InstitutionId,
            InstitutionName = b.Institution?.Name ?? string.Empty,
            LibraryId = b.LibraryId,
            LibraryName = b.Library?.Name ?? string.Empty,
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

        return Result.Success(new PagedList<BranchDto>(dtos, totalCount, request.PageNumber, request.PageSize));
    }

    public async Task<Result<BranchDto>> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = _context.Branches
            .AsNoTracking()
            .Include(b => b.Library)
            .Include(b => b.Institution)
            .Include(b => b.OperatingHours)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(b => b.TenantId == _tenantContext.TenantId);
        }

        var branch = await query.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (branch == null)
        {
            return Result.Failure<BranchDto>(Error.NotFound("Branch.NotFound", "Branch not found or access denied."));
        }

        var dto = new BranchDto
        {
            Id = branch.Id,
            TenantId = branch.TenantId,
            InstitutionId = branch.InstitutionId,
            InstitutionName = branch.Institution?.Name ?? string.Empty,
            LibraryId = branch.LibraryId,
            LibraryName = branch.Library?.Name ?? string.Empty,
            Code = branch.Code,
            Name = branch.Name,
            Address = branch.Address,
            PhoneNumber = branch.PhoneNumber,
            Email = branch.Email,
            IsMainBranch = branch.IsMainBranch,
            Status = branch.Status,
            IsActive = branch.IsActive,
            CreatedAtUtc = branch.CreatedAtUtc,
            OperatingHours = branch.OperatingHours.Select(o => new OperatingHourDto
            {
                Id = o.Id,
                BranchId = o.BranchId,
                DayOfWeek = o.DayOfWeek,
                OpenTime = o.OpenTime,
                CloseTime = o.CloseTime,
                IsClosed = o.IsClosed,
                SpecialNotes = o.SpecialNotes
            }).OrderBy(o => o.DayOfWeek).ToList()
        };

        return Result.Success(dto);
    }

    public async Task<Result<BranchDto>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result.Failure<BranchDto>(Error.Validation("Branch.CodeRequired", "Branch code is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<BranchDto>(Error.Validation("Branch.NameRequired", "Branch name is required."));
        }

        var tenantId = _tenantContext.TenantId ?? Guid.Empty;

        // Verify parent library exists and belongs to this tenant
        var library = await _context.Libraries
            .FirstOrDefaultAsync(l => l.Id == request.LibraryId, cancellationToken);
        if (library == null)
        {
            return Result.Failure<BranchDto>(Error.NotFound("Library.NotFound", "Parent library not found."));
        }

        if (!_tenantContext.IsBypassEnabled && library.TenantId != tenantId)
        {
            return Result.Failure<BranchDto>(Error.Forbidden("Library.CrossTenantAccess", "Cannot create a branch under a library from another tenant."));
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var exists = await _context.Branches
            .AnyAsync(b => b.TenantId == tenantId && b.LibraryId == request.LibraryId && b.Code.ToUpper() == normalizedCode, cancellationToken);
        if (exists)
        {
            return Result.Failure<BranchDto>(Error.Conflict("Branch.CodeExists", $"A branch with code '{normalizedCode}' already exists under this library."));
        }

        // If marked as main branch, unmark any existing main branch for this library
        if (request.IsMainBranch)
        {
            var existingMains = await _context.Branches
                .Where(b => b.LibraryId == request.LibraryId && b.IsMainBranch)
                .ToListAsync(cancellationToken);
            foreach (var main in existingMains)
            {
                main.IsMainBranch = false;
            }
        }

        var branch = new Branch(tenantId)
        {
            LibraryId = request.LibraryId,
            InstitutionId = library.InstitutionId, // Denormalized for strict hierarchy and fast tenant scoping
            Code = normalizedCode,
            Name = request.Name.Trim(),
            Address = request.Address?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Email = request.Email?.Trim(),
            IsMainBranch = request.IsMainBranch,
            Status = "Active",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _currentUser.Username
        };

        if (request.OperatingHours != null && request.OperatingHours.Count > 0)
        {
            foreach (var h in request.OperatingHours)
            {
                branch.OperatingHours.Add(new OperatingHour(tenantId)
                {
                    BranchId = branch.Id,
                    DayOfWeek = h.DayOfWeek,
                    OpenTime = h.OpenTime,
                    CloseTime = h.CloseTime,
                    IsClosed = h.IsClosed,
                    SpecialNotes = h.SpecialNotes?.Trim()
                });
            }
        }

        await _context.Branches.AddAsync(branch, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Branch created: {Name} (Code: {Code}, LibraryId: {LibraryId})", branch.Name, branch.Code, branch.LibraryId);

        return await GetBranchByIdAsync(branch.Id, cancellationToken);
    }

    public async Task<Result<BranchDto>> UpdateBranchAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (branch == null)
        {
            return Result.Failure<BranchDto>(Error.NotFound("Branch.NotFound", "Branch not found."));
        }

        if (!_tenantContext.IsBypassEnabled && branch.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<BranchDto>(Error.Forbidden("Branch.CrossTenantAccess", "Access denied."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<BranchDto>(Error.Validation("Branch.NameRequired", "Branch name is required."));
        }

        if (request.IsMainBranch && !branch.IsMainBranch)
        {
            var existingMains = await _context.Branches
                .Where(b => b.LibraryId == branch.LibraryId && b.Id != id && b.IsMainBranch)
                .ToListAsync(cancellationToken);
            foreach (var main in existingMains)
            {
                main.IsMainBranch = false;
            }
        }

        branch.Name = request.Name.Trim();
        branch.Address = request.Address?.Trim();
        branch.PhoneNumber = request.PhoneNumber?.Trim();
        branch.Email = request.Email?.Trim();
        branch.IsMainBranch = request.IsMainBranch;
        branch.LastModifiedAtUtc = DateTime.UtcNow;
        branch.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetBranchByIdAsync(branch.Id, cancellationToken);
    }

    public async Task<Result<bool>> UpdateBranchStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (branch == null)
        {
            return Result.Failure<bool>(Error.NotFound("Branch.NotFound", "Branch not found."));
        }

        if (!_tenantContext.IsBypassEnabled && branch.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Branch.CrossTenantAccess", "Access denied."));
        }

        var validStatuses = new[] { "Active", "Inactive", "Suspended" };
        if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Failure<bool>(Error.Validation("Branch.InvalidStatus", $"Status must be one of: {string.Join(", ", validStatuses)}"));
        }

        branch.Status = status;
        branch.IsActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
        branch.LastModifiedAtUtc = DateTime.UtcNow;
        branch.LastModifiedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Branch status updated: ID {Id}, Status: {Status}", branch.Id, status);

        return Result.Success(true);
    }

    public async Task<Result<bool>> DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (branch == null)
        {
            return Result.Failure<bool>(Error.NotFound("Branch.NotFound", "Branch not found."));
        }

        if (!_tenantContext.IsBypassEnabled && branch.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Branch.CrossTenantAccess", "Access denied."));
        }

        // Soft delete branch
        branch.IsDeleted = true;
        branch.DeletedAtUtc = DateTime.UtcNow;
        branch.DeletedBy = _currentUser.Username;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Branch deleted: {Name} (ID: {Id})", branch.Name, branch.Id);

        return Result.Success(true);
    }

    public async Task<Result<bool>> UpdateBranchOperatingHoursAsync(Guid branchId, List<CreateOperatingHourRequest> hours, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches
            .Include(b => b.OperatingHours)
            .FirstOrDefaultAsync(b => b.Id == branchId, cancellationToken);

        if (branch == null)
        {
            return Result.Failure<bool>(Error.NotFound("Branch.NotFound", "Branch not found."));
        }

        if (!_tenantContext.IsBypassEnabled && branch.TenantId != _tenantContext.TenantId)
        {
            return Result.Failure<bool>(Error.Forbidden("Branch.CrossTenantAccess", "Access denied."));
        }

        _context.OperatingHours.RemoveRange(branch.OperatingHours);

        if (hours != null && hours.Count > 0)
        {
            foreach (var h in hours)
            {
                await _context.OperatingHours.AddAsync(new OperatingHour(branch.TenantId)
                {
                    BranchId = branchId,
                    DayOfWeek = h.DayOfWeek,
                    OpenTime = h.OpenTime,
                    CloseTime = h.CloseTime,
                    IsClosed = h.IsClosed,
                    SpecialNotes = h.SpecialNotes?.Trim()
                }, cancellationToken);
            }
        }

        branch.LastModifiedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Branch operating hours updated for Branch ID {BranchId}", branchId);
        return Result.Success(true);
    }
}
