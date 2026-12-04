using System.Diagnostics;
using System.Runtime.InteropServices;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Platform;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Platform;

public class PlatformAdminService : IPlatformAdminService
{
    private readonly LmsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly ILogger<PlatformAdminService> _logger;
    private readonly ITenantStore? _tenantStore;
    private static readonly DateTime ProcessStartTimeUtc = DateTime.UtcNow;

    public PlatformAdminService(
        LmsDbContext dbContext,
        ICurrentUser currentUser,
        IAuditService auditService,
        ILogger<PlatformAdminService> logger,
        ITenantStore? tenantStore = null)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _auditService = auditService;
        _logger = logger;
        _tenantStore = tenantStore;
    }

    private bool IsAuthorizedPlatformAdmin =>
        string.Equals(_currentUser.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(_currentUser.Role, "PlatformAdmin", StringComparison.OrdinalIgnoreCase) ||
        _currentUser.Permissions.Contains(Permissions.Platform.Manage) ||
        _currentUser.Permissions.Contains(Permissions.Platform.Tenants);

    public async Task<Result<IReadOnlyList<PlatformTenantDetailDto>>> GetAllTenantsAsync(CancellationToken ct = default)
    {
        if (!IsAuthorizedPlatformAdmin)
        {
            return Result.Failure<IReadOnlyList<PlatformTenantDetailDto>>(
                Error.Unauthorized("Platform.Unauthorized", "Platform Super Admin credentials required."));
        }

        var tenants = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(ct);

        var institutionsCountByTenant = await _dbContext.Institutions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .GroupBy(i => i.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var librariesCountByTenant = await _dbContext.Libraries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .GroupBy(l => l.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var branchesCountByTenant = await _dbContext.Branches
            .IgnoreQueryFilters()
            .AsNoTracking()
            .GroupBy(b => b.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var usersCountByTenant = await _dbContext.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => u.TenantId.HasValue)
            .GroupBy(u => u.TenantId!.Value)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var booksCountByTenant = await _dbContext.Books
            .IgnoreQueryFilters()
            .AsNoTracking()
            .GroupBy(b => b.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var copiesCountByTenant = await _dbContext.BookCopies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .GroupBy(c => c.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        var dtos = tenants.Select(t => new PlatformTenantDetailDto
        {
            TenantId = t.Id,
            Code = t.Code,
            Name = t.Name,
            SubscriptionPlan = t.SubscriptionPlan,
            Status = t.Status,
            AdminEmail = t.AdminEmail,
            CustomDomain = t.CustomDomain,
            CreatedAtUtc = t.CreatedAtUtc,
            InstitutionsCount = institutionsCountByTenant.GetValueOrDefault(t.Id),
            LibrariesCount = librariesCountByTenant.GetValueOrDefault(t.Id),
            BranchesCount = branchesCountByTenant.GetValueOrDefault(t.Id),
            UsersCount = usersCountByTenant.GetValueOrDefault(t.Id),
            BooksCount = booksCountByTenant.GetValueOrDefault(t.Id),
            CopiesCount = copiesCountByTenant.GetValueOrDefault(t.Id)
        }).ToList();

        return Result.Success<IReadOnlyList<PlatformTenantDetailDto>>(dtos);
    }

    public async Task<Result<PlatformTenantDetailDto>> GetTenantByIdAsync(Guid tenantId, CancellationToken ct = default)
    {
        if (!IsAuthorizedPlatformAdmin)
        {
            return Result.Failure<PlatformTenantDetailDto>(
                Error.Unauthorized("Platform.Unauthorized", "Platform Super Admin credentials required."));
        }

        var tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant == null)
        {
            return Result.Failure<PlatformTenantDetailDto>(
                Error.NotFound("Tenant.NotFound", $"Tenant with ID '{tenantId}' was not found."));
        }

        var instCount = await _dbContext.Institutions.IgnoreQueryFilters().CountAsync(i => i.TenantId == tenantId, ct);
        var libCount = await _dbContext.Libraries.IgnoreQueryFilters().CountAsync(l => l.TenantId == tenantId, ct);
        var branchCount = await _dbContext.Branches.IgnoreQueryFilters().CountAsync(b => b.TenantId == tenantId, ct);
        var userCount = await _dbContext.Users.IgnoreQueryFilters().CountAsync(u => u.TenantId == tenantId, ct);
        var bookCount = await _dbContext.Books.IgnoreQueryFilters().CountAsync(b => b.TenantId == tenantId, ct);
        var copyCount = await _dbContext.BookCopies.IgnoreQueryFilters().CountAsync(c => c.TenantId == tenantId, ct);

        var dto = new PlatformTenantDetailDto
        {
            TenantId = tenant.Id,
            Code = tenant.Code,
            Name = tenant.Name,
            SubscriptionPlan = tenant.SubscriptionPlan,
            Status = tenant.Status,
            AdminEmail = tenant.AdminEmail,
            CustomDomain = tenant.CustomDomain,
            CreatedAtUtc = tenant.CreatedAtUtc,
            InstitutionsCount = instCount,
            LibrariesCount = libCount,
            BranchesCount = branchCount,
            UsersCount = userCount,
            BooksCount = bookCount,
            CopiesCount = copyCount
        };

        return Result.Success(dto);
    }

    public async Task<Result<bool>> UpdateTenantStatusAsync(Guid tenantId, UpdateTenantStatusRequest request, CancellationToken ct = default)
    {
        if (!IsAuthorizedPlatformAdmin)
        {
            return Result.Failure<bool>(
                Error.Unauthorized("Platform.Unauthorized", "Platform Super Admin credentials required."));
        }

        var validStatuses = new[] { "Active", "Suspended", "Archived" };
        if (!validStatuses.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Failure<bool>(
                Error.Validation("Tenant.InvalidStatus", $"Status must be one of: {string.Join(", ", validStatuses)}."));
        }

        var tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant == null)
        {
            return Result.Failure<bool>(
                Error.NotFound("Tenant.NotFound", $"Tenant with ID '{tenantId}' was not found."));
        }

        var oldStatus = tenant.Status;
        tenant.Status = request.Status;

        await _dbContext.SaveChangesAsync(ct);

        _tenantStore?.Upsert(new TenantInfo(tenant.Id, tenant.Code, tenant.Name, tenant.Status, tenant.CustomDomain));

        await _auditService.RecordAuditLogAsync(new CreateAuditLogRequest
        {
            Action = "UpdateTenantStatus",
            EntityType = "Tenant",
            EntityId = tenant.Id.ToString(),
            OldValuesJson = $"{{\"Status\":\"{oldStatus}\"}}",
            NewValuesJson = $"{{\"Status\":\"{request.Status}\",\"Reason\":\"{request.Reason}\"}}"
        }, ct);

        _logger.LogInformation("Tenant {TenantId} ({Code}) status changed from {OldStatus} to {NewStatus}. Reason: {Reason}",
            tenant.Id, tenant.Code, oldStatus, request.Status, request.Reason);

        return Result.Success(true);
    }

    public async Task<Result<PlatformSystemDiagnosticsDto>> GetSystemDiagnosticsAsync(CancellationToken ct = default)
    {
        if (!IsAuthorizedPlatformAdmin)
        {
            return Result.Failure<PlatformSystemDiagnosticsDto>(
                Error.Unauthorized("Platform.Unauthorized", "Platform Super Admin credentials required."));
        }

        var sw = Stopwatch.StartNew();
        var totalTenants = await _dbContext.Tenants.IgnoreQueryFilters().CountAsync(ct);
        sw.Stop();

        var activeTenants = await _dbContext.Tenants.IgnoreQueryFilters().CountAsync(t => t.Status == "Active", ct);
        var suspendedTenants = await _dbContext.Tenants.IgnoreQueryFilters().CountAsync(t => t.Status == "Suspended", ct);
        var totalInst = await _dbContext.Institutions.IgnoreQueryFilters().CountAsync(ct);
        var totalUsers = await _dbContext.Users.IgnoreQueryFilters().CountAsync(ct);

        var dto = new PlatformSystemDiagnosticsDto
        {
            RuntimeVersion = Environment.Version.ToString(),
            FrameworkDescription = RuntimeInformation.FrameworkDescription,
            MachineName = Environment.MachineName,
            OsArchitecture = RuntimeInformation.OSArchitecture.ToString(),
            ServerUptime = DateTime.UtcNow - ProcessStartTimeUtc,
            DatabaseLatencyMs = Math.Round(sw.Elapsed.TotalMilliseconds, 2),
            TotalTenants = totalTenants,
            ActiveTenants = activeTenants,
            SuspendedTenants = suspendedTenants,
            TotalInstitutions = totalInst,
            TotalPlatformUsers = totalUsers,
            TimestampUtc = DateTime.UtcNow
        };

        return Result.Success(dto);
    }
}
