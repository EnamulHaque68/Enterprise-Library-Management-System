using System.Globalization;
using System.Text.Json;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Settings;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Settings;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Settings;

public class LibraryPolicyService : ILibraryPolicyService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly ILogger<LibraryPolicyService> _logger;

    public LibraryPolicyService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IAuditService auditService,
        ILogger<LibraryPolicyService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _auditService = auditService;
        _logger = logger;
    }

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    public async Task<Result<LibraryPolicyDto>> GetPolicyAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var settingsQuery = _dbContext.SystemSettings
            .AsNoTracking()
            .Where(s => s.TenantId == CurrentTenantId);

        var tenantPolicyMap = await settingsQuery
            .Where(s => s.SettingKey.StartsWith("Policy."))
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue, ct);

        Dictionary<string, string> branchPolicyMap = new();
        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            var branchPrefix = $"Branch:{branchId.Value}:Policy.";
            var branchSettings = await settingsQuery
                .Where(s => s.SettingKey.StartsWith(branchPrefix))
                .ToListAsync(ct);

            branchPolicyMap = branchSettings.ToDictionary(
                s => s.SettingKey[branchPrefix.Length..],
                s => s.SettingValue);
        }

        string Resolve(string key, string fallback)
        {
            if (branchPolicyMap.TryGetValue(key, out var bVal)) return bVal;
            if (tenantPolicyMap.TryGetValue($"Policy.{key}", out var tVal)) return tVal;
            return fallback;
        }

        var policy = new LibraryPolicyDto
        {
            MaxLoansAllowed = int.TryParse(Resolve("MaxLoansAllowed", "5"), out var mla) ? mla : 5,
            DefaultLoanDurationDays = int.TryParse(Resolve("DefaultLoanDurationDays", "14"), out var dld) ? dld : 14,
            MaxRenewalCount = int.TryParse(Resolve("MaxRenewalCount", "2"), out var mrc) ? mrc : 2,
            RenewalDurationDays = int.TryParse(Resolve("RenewalDurationDays", "14"), out var rdd) ? rdd : 14,
            OverdueFineRatePerDay = decimal.TryParse(Resolve("OverdueFineRatePerDay", "0.50"), NumberStyles.Any, CultureInfo.InvariantCulture, out var ofr) ? ofr : 0.50m,
            GracePeriodDays = int.TryParse(Resolve("GracePeriodDays", "1"), out var gpd) ? gpd : 1,
            MaxFineAmountCap = decimal.TryParse(Resolve("MaxFineAmountCap", "25.00"), NumberStyles.Any, CultureInfo.InvariantCulture, out var mfc) ? mfc : 25.00m,
            BlockBorrowingOnFinesThreshold = decimal.TryParse(Resolve("BlockBorrowingOnFinesThreshold", "10.00"), NumberStyles.Any, CultureInfo.InvariantCulture, out var bbf) ? bbf : 10.00m,
            MaxActiveReservations = int.TryParse(Resolve("MaxActiveReservations", "3"), out var mar) ? mar : 3,
            HoldPickupWindowDays = int.TryParse(Resolve("HoldPickupWindowDays", "3"), out var hpw) ? hpw : 3,
            BlockRenewalOnHoldConflict = !bool.TryParse(Resolve("BlockRenewalOnHoldConflict", "true"), out var brh) || brh,
            AllowDuplicateReservations = bool.TryParse(Resolve("AllowDuplicateReservations", "false"), out var adr) && adr,
            Scope = branchId.HasValue ? "Branch" : "Tenant",
            BranchId = branchId,
            LastModifiedUtc = DateTime.UtcNow
        };

        return Result.Success(policy);
    }

    public async Task<Result<LibraryPolicyDto>> UpdatePolicyAsync(UpdateLibraryPolicyRequest request, Guid? branchId = null, CancellationToken ct = default)
    {
        var validationError = ValidatePolicyRequest(request);
        if (validationError != null)
        {
            return Result.Failure<LibraryPolicyDto>(validationError);
        }

        var prefix = branchId.HasValue && branchId.Value != Guid.Empty
            ? $"Branch:{branchId.Value}:Policy."
            : "Policy.";

        var valuesToSave = new Dictionary<string, string>
        {
            ["MaxLoansAllowed"] = request.MaxLoansAllowed.ToString(),
            ["DefaultLoanDurationDays"] = request.DefaultLoanDurationDays.ToString(),
            ["MaxRenewalCount"] = request.MaxRenewalCount.ToString(),
            ["RenewalDurationDays"] = request.RenewalDurationDays.ToString(),
            ["OverdueFineRatePerDay"] = request.OverdueFineRatePerDay.ToString("F2", CultureInfo.InvariantCulture),
            ["GracePeriodDays"] = request.GracePeriodDays.ToString(),
            ["MaxFineAmountCap"] = request.MaxFineAmountCap.ToString("F2", CultureInfo.InvariantCulture),
            ["BlockBorrowingOnFinesThreshold"] = request.BlockBorrowingOnFinesThreshold.ToString("F2", CultureInfo.InvariantCulture),
            ["MaxActiveReservations"] = request.MaxActiveReservations.ToString(),
            ["HoldPickupWindowDays"] = request.HoldPickupWindowDays.ToString(),
            ["BlockRenewalOnHoldConflict"] = request.BlockRenewalOnHoldConflict.ToString().ToLowerInvariant(),
            ["AllowDuplicateReservations"] = request.AllowDuplicateReservations.ToString().ToLowerInvariant()
        };

        foreach (var (key, val) in valuesToSave)
        {
            var fullKey = $"{prefix}{key}";
            var setting = await _dbContext.SystemSettings
                .FirstOrDefaultAsync(s => s.TenantId == CurrentTenantId && s.SettingKey == fullKey, ct);

            if (setting != null)
            {
                setting.SettingValue = val;
            }
            else
            {
                var newSetting = new SystemSetting
                {
                    TenantId = CurrentTenantId,
                    SettingKey = fullKey,
                    SettingValue = val,
                    DataType = key.Contains("Rate") || key.Contains("Cap") || key.Contains("Threshold") ? "Number" :
                               key.Contains("Block") || key.Contains("Allow") ? "Boolean" : "Number",
                    Description = $"Library policy parameter for {key}",
                    IsEncrypted = false
                };
                await _dbContext.SystemSettings.AddAsync(newSetting, ct);
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        await _auditService.RecordAuditLogAsync(new CreateAuditLogRequest
        {
            Action = "UpdateLibraryPolicy",
            EntityType = "LibraryPolicy",
            EntityId = branchId.HasValue ? $"Branch:{branchId.Value}" : "Tenant",
            NewValuesJson = JsonSerializer.Serialize(valuesToSave)
        }, ct);

        _logger.LogInformation("Library policy updated successfully for Tenant {TenantId}, Branch: {BranchId}",
            CurrentTenantId, branchId);

        return await GetPolicyAsync(branchId, ct);
    }

    private static Error? ValidatePolicyRequest(UpdateLibraryPolicyRequest r)
    {
        if (r.MaxLoansAllowed < 1 || r.MaxLoansAllowed > 100)
            return Error.Validation("Policy.InvalidMaxLoans", "Max loans allowed must be between 1 and 100.");

        if (r.DefaultLoanDurationDays < 1 || r.DefaultLoanDurationDays > 180)
            return Error.Validation("Policy.InvalidLoanDuration", "Default loan duration must be between 1 and 180 days.");

        if (r.MaxRenewalCount < 0 || r.MaxRenewalCount > 20)
            return Error.Validation("Policy.InvalidRenewalCount", "Max renewal count must be between 0 and 20.");

        if (r.OverdueFineRatePerDay < 0 || r.OverdueFineRatePerDay > 500)
            return Error.Validation("Policy.InvalidFineRate", "Overdue fine rate must be between $0.00 and $500.00 per day.");

        if (r.GracePeriodDays < 0 || r.GracePeriodDays > 30)
            return Error.Validation("Policy.InvalidGracePeriod", "Grace period must be between 0 and 30 days.");

        if (r.MaxFineAmountCap < 0)
            return Error.Validation("Policy.InvalidFineCap", "Max fine cap cannot be negative.");

        if (r.MaxActiveReservations < 0 || r.MaxActiveReservations > 50)
            return Error.Validation("Policy.InvalidMaxReservations", "Max active reservations must be between 0 and 50.");

        return null;
    }
}
