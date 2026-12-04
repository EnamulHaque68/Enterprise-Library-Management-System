using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Members;

public class MembershipLifecycleService : IMembershipLifecycleService
{
    private readonly LmsDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<MembershipLifecycleService> _logger;

    public MembershipLifecycleService(
        LmsDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<MembershipLifecycleService> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<MembershipRenewalDto>> RenewMembershipAsync(Guid memberId, RenewMembershipRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            return Result.Failure<MembershipRenewalDto>(Error.Validation("Tenant.Required", "Tenant context is required."));

        var member = await _context.Members
            .Include(m => m.MembershipType)
            .Include(m => m.StatusHistories)
            .Include(m => m.Renewals)
            .FirstOrDefaultAsync(m => m.Id == memberId && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<MembershipRenewalDto>(Error.NotFound("Member.NotFound", $"Member with ID '{memberId}' was not found."));

        if (member.Status.Equals("Blacklisted", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<MembershipRenewalDto>(Error.Validation("Member.Blacklisted", "Cannot renew a blacklisted member."));

        // Determine target membership type
        var targetTypeId = request.MembershipTypeId ?? member.MembershipTypeId;
        var membershipType = await _context.MembershipTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(mt => mt.Id == targetTypeId && !mt.IsDeleted, ct);

        if (membershipType == null)
            return Result.Failure<MembershipRenewalDto>(Error.NotFound("MembershipType.NotFound", "The specified membership type does not exist."));

        var durationMonths = request.ExtensionMonths.HasValue && request.ExtensionMonths.Value > 0
            ? request.ExtensionMonths.Value
            : (membershipType.DurationMonths > 0 ? membershipType.DurationMonths : 12);

        var previousExpiry = member.MembershipExpiryDate;
        var now = DateTime.UtcNow;

        // If member is expired, renewal starts from now. If active, extends from current expiry date.
        var baseDate = previousExpiry > now ? previousExpiry : now;
        var newExpiry = baseDate.AddMonths(durationMonths);

        // Update member fields
        member.MembershipExpiryDate = newExpiry;
        member.MembershipTypeId = targetTypeId;

        // If member was inactive or expired, reactivate
        if (member.Status.Equals("Expired", StringComparison.OrdinalIgnoreCase) ||
            member.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
        {
            var prev = member.Status;
            member.Status = "Active";
            var statusHistory = new MemberStatusHistory(tenantId.Value)
            {
                MemberId = member.Id,
                PreviousStatus = prev,
                NewStatus = "Active",
                Reason = $"Reactivated upon membership renewal until {newExpiry:yyyy-MM-dd}",
                ChangedAtUtc = now,
                ChangedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "System"
            };
            await _context.MemberStatusHistories.AddAsync(statusHistory, ct);
        }

        var processedBy = _currentUser.Username ?? _currentUser.UserId?.ToString() ?? "System";

        var renewal = new MembershipRenewal(tenantId.Value)
        {
            MemberId = member.Id,
            MembershipTypeId = targetTypeId,
            PreviousExpiryDate = previousExpiry,
            NewExpiryDate = newExpiry,
            RenewalDate = now,
            FeePaid = request.FeePaid,
            PaymentReference = request.PaymentReference?.Trim(),
            ProcessedBy = processedBy,
            Notes = request.Notes?.Trim()
        };

        await _context.MembershipRenewals.AddAsync(renewal, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Member '{MembershipNumber}' membership renewed until '{Expiry}'.", member.MembershipNumber, newExpiry);

        return Result.Success(new MembershipRenewalDto
        {
            Id = renewal.Id,
            TenantId = renewal.TenantId,
            MemberId = member.Id,
            MemberName = $"{member.FirstName} {member.LastName}".Trim(),
            MembershipTypeId = targetTypeId,
            MembershipTypeName = membershipType.Name,
            PreviousExpiryDate = previousExpiry,
            NewExpiryDate = newExpiry,
            RenewalDate = now,
            FeePaid = renewal.FeePaid,
            PaymentReference = renewal.PaymentReference,
            ProcessedBy = renewal.ProcessedBy,
            Notes = renewal.Notes,
            CreatedAtUtc = renewal.CreatedAtUtc
        });
    }

    public async Task<Result<int>> ProcessExpiredMembershipsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var expiredMembers = await _context.Members
            .Include(m => m.StatusHistories)
            .Where(m => m.Status == "Active" && m.MembershipExpiryDate < now && !m.IsDeleted)
            .ToListAsync(ct);

        if (expiredMembers.Count == 0)
            return Result.Success(0);

        foreach (var member in expiredMembers)
        {
            member.Status = "Expired";
            var statusHistory = new MemberStatusHistory(member.TenantId)
            {
                MemberId = member.Id,
                PreviousStatus = "Active",
                NewStatus = "Expired",
                Reason = "Automated membership expiry scheduled processing",
                ChangedAtUtc = now,
                ChangedBy = "Worker.ExpiryEngine"
            };
            await _context.MemberStatusHistories.AddAsync(statusHistory, ct);
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Automated job expired {Count} member memberships.", expiredMembers.Count);

        return Result.Success(expiredMembers.Count);
    }

    public async Task<Result<IReadOnlyList<MembershipRenewalDto>>> GetRenewalHistoryAsync(Guid memberId, CancellationToken ct = default)
    {
        var member = await _context.Members
            .Include(m => m.Renewals)
                .ThenInclude(r => r.MembershipType)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == memberId && !m.IsDeleted, ct);

        if (member == null)
            return Result.Failure<IReadOnlyList<MembershipRenewalDto>>(Error.NotFound("Member.NotFound", "The specified member was not found."));

        var list = member.Renewals
            .Where(r => !r.IsDeleted)
            .OrderByDescending(r => r.RenewalDate)
            .Select(r => new MembershipRenewalDto
            {
                Id = r.Id,
                TenantId = r.TenantId,
                MemberId = r.MemberId,
                MemberName = $"{member.FirstName} {member.LastName}".Trim(),
                MembershipTypeId = r.MembershipTypeId,
                MembershipTypeName = r.MembershipType != null ? r.MembershipType.Name : string.Empty,
                PreviousExpiryDate = r.PreviousExpiryDate,
                NewExpiryDate = r.NewExpiryDate,
                RenewalDate = r.RenewalDate,
                FeePaid = r.FeePaid,
                PaymentReference = r.PaymentReference,
                ProcessedBy = r.ProcessedBy,
                Notes = r.Notes,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToList();

        return Result.Success<IReadOnlyList<MembershipRenewalDto>>(list);
    }

    public async Task<Result<IReadOnlyList<MemberStatusHistoryDto>>> GetStatusHistoryAsync(Guid memberId, CancellationToken ct = default)
    {
        var histories = await _context.MemberStatusHistories
            .AsNoTracking()
            .Where(sh => sh.MemberId == memberId && !sh.IsDeleted)
            .OrderByDescending(sh => sh.ChangedAtUtc)
            .Select(sh => new MemberStatusHistoryDto
            {
                Id = sh.Id,
                MemberId = sh.MemberId,
                PreviousStatus = sh.PreviousStatus,
                NewStatus = sh.NewStatus,
                Reason = sh.Reason,
                ChangedAtUtc = sh.ChangedAtUtc,
                ChangedBy = sh.ChangedBy
            })
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<MemberStatusHistoryDto>>(histories);
    }
}
