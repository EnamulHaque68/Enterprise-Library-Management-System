using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class MembershipTypeService : IMembershipTypeService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MembershipTypeService> _logger;

    public MembershipTypeService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ILogger<MembershipTypeService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<MembershipTypeDto>>> GetMembershipTypesAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;

        var query = _context.MembershipTypes
            .Include(mt => mt.Members)
            .AsNoTracking()
            .Where(mt => !mt.IsDeleted);

        if (!includeInactive)
        {
            query = query.Where(mt => mt.IsActive);
        }

        var types = await query
            .OrderBy(mt => mt.Name)
            .Select(mt => new MembershipTypeDto
            {
                Id = mt.Id,
                TenantId = mt.TenantId,
                Name = mt.Name,
                Code = mt.Code,
                Description = mt.Description,
                Category = mt.Category,
                DurationMonths = mt.DurationMonths,
                MembershipFee = mt.MembershipFee,
                MaxSimultaneousLoans = mt.MaxSimultaneousLoans,
                LoanPeriodDays = mt.LoanPeriodDays,
                GracePeriodDays = mt.GracePeriodDays,
                MaxRenewalCount = mt.MaxRenewalCount,
                DailyFineAmount = mt.DailyFineAmount,
                MaxFineThreshold = mt.MaxFineThreshold,
                RequiresApproval = mt.RequiresApproval,
                IsActive = mt.IsActive,
                ActiveMemberCount = mt.Members.Count(m => !m.IsDeleted && m.Status == "Active"),
                CreatedAtUtc = mt.CreatedAtUtc
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<MembershipTypeDto>>(types);
    }

    public async Task<Result<MembershipTypeDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var mt = await _context.MembershipTypes
            .Include(m => m.Members)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        if (mt == null)
            return Result.Failure<MembershipTypeDto>(Error.NotFound("MembershipType.NotFound", $"Membership type with ID '{id}' was not found."));

        return Result.Success(new MembershipTypeDto
        {
            Id = mt.Id,
            TenantId = mt.TenantId,
            Name = mt.Name,
            Code = mt.Code,
            Description = mt.Description,
            Category = mt.Category,
            DurationMonths = mt.DurationMonths,
            MembershipFee = mt.MembershipFee,
            MaxSimultaneousLoans = mt.MaxSimultaneousLoans,
            LoanPeriodDays = mt.LoanPeriodDays,
            GracePeriodDays = mt.GracePeriodDays,
            MaxRenewalCount = mt.MaxRenewalCount,
            DailyFineAmount = mt.DailyFineAmount,
            MaxFineThreshold = mt.MaxFineThreshold,
            RequiresApproval = mt.RequiresApproval,
            IsActive = mt.IsActive,
            ActiveMemberCount = mt.Members.Count(m => !m.IsDeleted && m.Status == "Active"),
            CreatedAtUtc = mt.CreatedAtUtc
        });
    }

    public async Task<Result<MembershipTypeDto>> CreateAsync(CreateMembershipTypeRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<MembershipTypeDto>(Error.Validation("Name.Required", "Membership type name is required."));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<MembershipTypeDto>(Error.Validation("Code.Required", "Membership type code is required."));

        var codeNormalized = request.Code.Trim().ToUpperInvariant();
        var codeExists = await _context.MembershipTypes
            .AnyAsync(mt => mt.Code.ToUpper() == codeNormalized && !mt.IsDeleted, ct);

        if (codeExists)
            return Result.Failure<MembershipTypeDto>(Error.Conflict("Code.Duplicate", $"A membership type with code '{codeNormalized}' already exists."));

        var type = new MembershipType(tenantId)
        {
            Name = request.Name.Trim(),
            Code = codeNormalized,
            Description = request.Description?.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim(),
            DurationMonths = request.DurationMonths > 0 ? request.DurationMonths : 12,
            MembershipFee = request.MembershipFee >= 0 ? request.MembershipFee : 0m,
            MaxSimultaneousLoans = request.MaxSimultaneousLoans > 0 ? request.MaxSimultaneousLoans : 5,
            LoanPeriodDays = request.LoanPeriodDays > 0 ? request.LoanPeriodDays : 14,
            GracePeriodDays = request.GracePeriodDays >= 0 ? request.GracePeriodDays : 0,
            MaxRenewalCount = request.MaxRenewalCount >= 0 ? request.MaxRenewalCount : 2,
            DailyFineAmount = request.DailyFineAmount >= 0 ? request.DailyFineAmount : 0.50m,
            MaxFineThreshold = request.MaxFineThreshold >= 0 ? request.MaxFineThreshold : 20.00m,
            RequiresApproval = request.RequiresApproval,
            IsActive = request.IsActive
        };

        await _context.MembershipTypes.AddAsync(type, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("MembershipType '{Code}' ({Name}) created.", type.Code, type.Name);
        return await GetByIdAsync(type.Id, ct);
    }

    public async Task<Result<MembershipTypeDto>> UpdateAsync(Guid id, UpdateMembershipTypeRequest request, CancellationToken ct = default)
    {
        var type = await _context.MembershipTypes
            .FirstOrDefaultAsync(mt => mt.Id == id && !mt.IsDeleted, ct);

        if (type == null)
            return Result.Failure<MembershipTypeDto>(Error.NotFound("MembershipType.NotFound", "The specified membership type does not exist."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<MembershipTypeDto>(Error.Validation("Name.Required", "Name is required."));

        type.Name = request.Name.Trim();
        type.Description = request.Description?.Trim();
        if (!string.IsNullOrWhiteSpace(request.Category)) type.Category = request.Category.Trim();
        if (request.DurationMonths > 0) type.DurationMonths = request.DurationMonths;
        if (request.MembershipFee >= 0) type.MembershipFee = request.MembershipFee;
        if (request.MaxSimultaneousLoans > 0) type.MaxSimultaneousLoans = request.MaxSimultaneousLoans;
        if (request.LoanPeriodDays > 0) type.LoanPeriodDays = request.LoanPeriodDays;
        if (request.GracePeriodDays >= 0) type.GracePeriodDays = request.GracePeriodDays;
        if (request.MaxRenewalCount >= 0) type.MaxRenewalCount = request.MaxRenewalCount;
        if (request.DailyFineAmount >= 0) type.DailyFineAmount = request.DailyFineAmount;
        if (request.MaxFineThreshold >= 0) type.MaxFineThreshold = request.MaxFineThreshold;
        type.RequiresApproval = request.RequiresApproval;
        type.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("MembershipType '{Code}' updated.", type.Code);

        return await GetByIdAsync(type.Id, ct);
    }

    public async Task<Result<bool>> ToggleStatusAsync(Guid id, CancellationToken ct = default)
    {
        var type = await _context.MembershipTypes
            .FirstOrDefaultAsync(mt => mt.Id == id && !mt.IsDeleted, ct);

        if (type == null)
            return Result.Failure<bool>(Error.NotFound("MembershipType.NotFound", "The specified membership type does not exist."));

        type.IsActive = !type.IsActive;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("MembershipType '{Code}' active status toggled to '{IsActive}'.", type.Code, type.IsActive);
        return Result.Success(true);
    }
}
