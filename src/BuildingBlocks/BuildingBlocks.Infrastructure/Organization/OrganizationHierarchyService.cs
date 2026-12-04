using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Organization;

public class OrganizationHierarchyService : IOrganizationHierarchyService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<OrganizationHierarchyService> _logger;

    public OrganizationHierarchyService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ILogger<OrganizationHierarchyService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Result<OrganizationalHierarchyDto>> GetHierarchyAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;

        var query = _context.Institutions
            .AsNoTracking()
            .Include(i => i.Libraries)
            .ThenInclude(l => l.Branches)
            .ThenInclude(b => b.OperatingHours)
            .AsQueryable();

        if (!_tenantContext.IsBypassEnabled)
        {
            query = query.Where(i => i.TenantId == tenantId);
        }

        var institutions = await query.OrderBy(i => i.Name).ToListAsync(cancellationToken);

        var hierarchy = new OrganizationalHierarchyDto
        {
            TenantId = tenantId,
            TenantName = _tenantContext.TenantName ?? "Institutional SaaS Platform",
            TenantCode = _tenantContext.TenantCode ?? "PLATFORM",
            Institutions = institutions.Select(i => new InstitutionHierarchyNode
            {
                Id = i.Id,
                Code = i.Code,
                Name = i.Name,
                Type = i.Type,
                Status = i.Status,
                IsActive = i.IsActive,
                Libraries = i.Libraries.Select(l => new LibraryHierarchyNode
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    Type = l.Type,
                    Status = l.Status,
                    IsActive = l.IsActive,
                    Branches = l.Branches.Select(b => new BranchHierarchyNode
                    {
                        Id = b.Id,
                        Code = b.Code,
                        Name = b.Name,
                        IsMainBranch = b.IsMainBranch,
                        Status = b.Status,
                        IsActive = b.IsActive,
                        Address = b.Address,
                        PhoneNumber = b.PhoneNumber,
                        Email = b.Email
                    }).OrderByDescending(b => b.IsMainBranch).ThenBy(b => b.Name).ToList()
                }).OrderBy(l => l.Name).ToList()
            }).ToList()
        };

        return Result.Success(hierarchy);
    }
}
