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

public class SettingsService : ISettingsService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditService _auditService;
    private readonly ILogger<SettingsService> _logger;

    public SettingsService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        IAuditService auditService,
        ILogger<SettingsService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _auditService = auditService;
        _logger = logger;
    }

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    private static readonly Dictionary<string, (string DefaultValue, string DataType, string Description)> DefaultCatalogue = new()
    {
        // General Settings
        ["General.LibraryName"] = ("Enterprise Central Library", "String", "Official public display name of the library system"),
        ["General.Tagline"] = ("Empowering Communities Through Knowledge", "String", "Secondary motto or brand tagline"),
        ["General.ContactEmail"] = ("contact@library.org", "String", "Primary support and public contact email address"),
        ["General.ContactPhone"] = ("+1-555-0199", "String", "Primary public telephone contact number"),
        ["General.WebsiteUrl"] = ("https://library.org", "String", "Official institutional website URL"),
        ["General.LogoUrl"] = ("", "String", "URL of the library institutional logo"),

        // Localization Settings
        ["Localization.DefaultLanguage"] = ("en-US", "String", "Default interface language code (e.g. en-US, bn-BD, es-ES)"),
        ["Localization.TimeZone"] = ("UTC", "String", "Standard IANA time zone identifier (e.g. UTC, Asia/Dhaka, America/New_York)"),
        ["Localization.DateFormat"] = ("YYYY-MM-DD", "String", "Display date format for tables and forms (e.g. YYYY-MM-DD, DD/MM/YYYY)"),
        ["Localization.TimeFormat"] = ("24h", "String", "Time display format (12h or 24h)"),
        ["Localization.CurrencySymbol"] = ("$", "String", "Currency display symbol (e.g. $, ৳, €, £)"),
        ["Localization.CurrencyCode"] = ("USD", "String", "ISO 4217 three-letter currency code (e.g. USD, BDT, EUR)"),

        // Security Settings
        ["Security.SessionTimeoutMinutes"] = ("30", "Number", "Inactivity timeout in minutes before requiring user re-authentication"),
        ["Security.MaxFailedLoginAttempts"] = ("5", "Number", "Consecutive failed login threshold triggering temporary account lockout"),
        ["Security.LockoutDurationMinutes"] = ("15", "Number", "Duration in minutes of temporary account lockout"),
        ["Security.PasswordExpirationDays"] = ("90", "Number", "Forced password rotation cycle in days (0 to disable)"),
        ["Security.AllowMultipleConcurrentSessions"] = ("true", "Boolean", "Allow staff and patrons to remain logged in across multiple devices"),

        // File Storage Settings
        ["FileStorage.MaxUploadSizeMb"] = ("50", "Number", "Maximum allowed individual file upload payload in megabytes"),
        ["FileStorage.AllowedExtensions"] = (".pdf,.epub,.docx,.txt,.jpg,.jpeg,.png", "String", "Comma-separated list of permitted file extensions"),
        ["FileStorage.VirusScanningEnabled"] = ("true", "Boolean", "Enforce antivirus inspection before committing binary file uploads"),

        // Notification Settings
        ["Notification.EnableEmailNotifications"] = ("true", "Boolean", "Deliver outgoing transactional alerts via configured SMTP service"),
        ["Notification.EnableInAppNotifications"] = ("true", "Boolean", "Deliver real-time in-app alerts via SignalR hubs"),
        ["Notification.DailyOverdueDigestHour"] = ("8", "Number", "Hour of the day (0-23 UTC) when automated overdue digests fire"),
        ["Notification.DueReminderDaysInAdvance"] = ("2", "Number", "Days prior to loan due date when courtesy reminder notices are triggered")
    };

    public async Task<Result<IReadOnlyList<SystemSettingDto>>> GetAllSettingsAsync(string? scope = null, Guid? scopeId = null, CancellationToken ct = default)
    {
        var settingsQuery = _dbContext.SystemSettings
            .AsNoTracking()
            .Where(s => s.TenantId == CurrentTenantId);

        var prefix = BuildScopePrefix(scope, scopeId);
        if (!string.IsNullOrEmpty(prefix))
        {
            settingsQuery = settingsQuery.Where(s => s.SettingKey.StartsWith(prefix));
        }

        var persisted = await settingsQuery.ToListAsync(ct);
        var persistedMap = persisted.ToDictionary(s => s.SettingKey);

        var resultList = new List<SystemSettingDto>();

        foreach (var (key, (defVal, dType, desc)) in DefaultCatalogue)
        {
            var fullKey = string.IsNullOrEmpty(prefix) ? key : $"{prefix}{key}";
            var category = ExtractCategory(key);

            if (persistedMap.TryGetValue(fullKey, out var setting))
            {
                resultList.Add(new SystemSettingDto
                {
                    Id = setting.Id,
                    SettingKey = key,
                    SettingValue = setting.SettingValue,
                    DataType = setting.DataType,
                    Category = category,
                    Description = setting.Description ?? desc,
                    Scope = scope ?? "Tenant",
                    ScopeId = scopeId,
                    IsEncrypted = setting.IsEncrypted,
                    UpdatedAtUtc = setting.CreatedAtUtc
                });
            }
            else
            {
                resultList.Add(new SystemSettingDto
                {
                    Id = Guid.Empty,
                    SettingKey = key,
                    SettingValue = defVal,
                    DataType = dType,
                    Category = category,
                    Description = desc,
                    Scope = scope ?? "Tenant",
                    ScopeId = scopeId,
                    IsEncrypted = false,
                    UpdatedAtUtc = null
                });
            }
        }

        return Result.Success<IReadOnlyList<SystemSettingDto>>(resultList);
    }

    public async Task<Result<IReadOnlyList<SystemSettingDto>>> GetSettingsByCategoryAsync(string category, string? scope = null, Guid? scopeId = null, CancellationToken ct = default)
    {
        var allResult = await GetAllSettingsAsync(scope, scopeId, ct);
        if (!allResult.IsSuccess) return allResult;

        var filtered = allResult.Value
            .Where(s => string.Equals(s.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Result.Success<IReadOnlyList<SystemSettingDto>>(filtered);
    }

    public async Task<Result<bool>> UpdateSettingsAsync(BatchUpdateSettingsRequest request, string? scope = null, Guid? scopeId = null, CancellationToken ct = default)
    {
        var validationError = ValidateSettingsBatch(request.Category, request.Settings);
        if (validationError != null)
        {
            return Result.Failure<bool>(validationError);
        }

        var prefix = BuildScopePrefix(scope, scopeId);
        var oldValues = new Dictionary<string, string>();
        var newValues = new Dictionary<string, string>();

        foreach (var (key, val) in request.Settings)
        {
            var catalogKey = key.Contains('.') ? key : $"{request.Category}.{key}";
            var fullKey = string.IsNullOrEmpty(prefix) ? catalogKey : $"{prefix}{catalogKey}";

            var existing = await _dbContext.SystemSettings
                .FirstOrDefaultAsync(s => s.TenantId == CurrentTenantId && s.SettingKey == fullKey, ct);

            if (existing != null)
            {
                oldValues[catalogKey] = existing.SettingValue;
                existing.SettingValue = val;
                existing.Description = DefaultCatalogue.TryGetValue(catalogKey, out var def) ? def.Description : null;
            }
            else
            {
                oldValues[catalogKey] = DefaultCatalogue.TryGetValue(catalogKey, out var def) ? def.DefaultValue : "";
                var dType = DefaultCatalogue.TryGetValue(catalogKey, out var def2) ? def2.DataType : "String";

                var newSetting = new SystemSetting
                {
                    TenantId = CurrentTenantId,
                    SettingKey = fullKey,
                    SettingValue = val,
                    DataType = dType,
                    Description = DefaultCatalogue.TryGetValue(catalogKey, out var def3) ? def3.Description : null,
                    IsEncrypted = false
                };
                await _dbContext.SystemSettings.AddAsync(newSetting, ct);
            }

            newValues[catalogKey] = val;
        }

        await _dbContext.SaveChangesAsync(ct);

        await _auditService.RecordAuditLogAsync(new CreateAuditLogRequest
        {
            Action = "UpdateSettings",
            EntityType = "SystemSetting",
            EntityId = $"{request.Category}:{scope ?? "Tenant"}",
            OldValuesJson = JsonSerializer.Serialize(oldValues),
            NewValuesJson = JsonSerializer.Serialize(newValues)
        }, ct);

        _logger.LogInformation("Updated {Count} settings in category {Category} for Tenant {TenantId}",
            request.Settings.Count, request.Category, CurrentTenantId);

        return Result.Success(true);
    }

    public async Task<Result<EffectiveSettingsDto>> GetEffectiveSettingsAsync(Guid? branchId = null, CancellationToken ct = default)
    {
        var tenantSettings = await _dbContext.SystemSettings
            .AsNoTracking()
            .Where(s => s.TenantId == CurrentTenantId && !s.SettingKey.StartsWith("Branch:"))
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue, ct);

        Dictionary<string, string> branchSettings = new();
        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            var branchPrefix = $"Branch:{branchId.Value}:";
            var rawBranchSettings = await _dbContext.SystemSettings
                .AsNoTracking()
                .Where(s => s.TenantId == CurrentTenantId && s.SettingKey.StartsWith(branchPrefix))
                .ToListAsync(ct);

            branchSettings = rawBranchSettings.ToDictionary(
                s => s.SettingKey[branchPrefix.Length..],
                s => s.SettingValue);
        }

        var effective = new Dictionary<string, string>();
        var sources = new Dictionary<string, string>();

        foreach (var (key, (defVal, _, _)) in DefaultCatalogue)
        {
            if (branchSettings.TryGetValue(key, out var bVal))
            {
                effective[key] = bVal;
                sources[key] = "BranchOverride";
            }
            else if (tenantSettings.TryGetValue(key, out var tVal))
            {
                effective[key] = tVal;
                sources[key] = "TenantSetting";
            }
            else
            {
                effective[key] = defVal;
                sources[key] = "SystemDefault";
            }
        }

        var dto = new EffectiveSettingsDto
        {
            Scope = branchId.HasValue ? "Branch" : "Tenant",
            BranchId = branchId,
            EffectiveValues = effective,
            Sources = sources
        };

        return Result.Success(dto);
    }

    public async Task<Result<bool>> ResetCategoryToDefaultsAsync(string category, string? scope = null, Guid? scopeId = null, CancellationToken ct = default)
    {
        var prefix = BuildScopePrefix(scope, scopeId);
        var targetPrefix = string.IsNullOrEmpty(prefix) ? $"{category}." : $"{prefix}{category}.";

        var persisted = await _dbContext.SystemSettings
            .Where(s => s.TenantId == CurrentTenantId && s.SettingKey.StartsWith(targetPrefix))
            .ToListAsync(ct);

        if (persisted.Count > 0)
        {
            _dbContext.SystemSettings.RemoveRange(persisted);
            await _dbContext.SaveChangesAsync(ct);
        }

        await _auditService.RecordAuditLogAsync(new CreateAuditLogRequest
        {
            Action = "ResetSettingsToDefault",
            EntityType = "SystemSetting",
            EntityId = $"{category}:{scope ?? "Tenant"}"
        }, ct);

        return Result.Success(true);
    }

    private static string BuildScopePrefix(string? scope, Guid? scopeId)
    {
        if (string.Equals(scope, "Branch", StringComparison.OrdinalIgnoreCase) && scopeId.HasValue)
        {
            return $"Branch:{scopeId.Value}:";
        }
        if (string.Equals(scope, "Institution", StringComparison.OrdinalIgnoreCase) && scopeId.HasValue)
        {
            return $"Institution:{scopeId.Value}:";
        }
        return string.Empty;
    }

    private static string ExtractCategory(string key)
    {
        var dot = key.IndexOf('.');
        return dot > 0 ? key[..dot] : "General";
    }

    private static Error? ValidateSettingsBatch(string category, Dictionary<string, string> settings)
    {
        foreach (var (rawKey, val) in settings)
        {
            var key = rawKey.Contains('.') ? rawKey : $"{category}.{rawKey}";

            if (DefaultCatalogue.TryGetValue(key, out var meta))
            {
                if (meta.DataType == "Number")
                {
                    if (!decimal.TryParse(val, out var num))
                    {
                        return Error.Validation("Settings.InvalidNumber", $"Setting '{key}' must be a valid numeric value.");
                    }
                    if (num < 0)
                    {
                        return Error.Validation("Settings.NegativeValue", $"Setting '{key}' cannot be negative.");
                    }
                }
                else if (meta.DataType == "Boolean")
                {
                    if (!bool.TryParse(val, out _))
                    {
                        return Error.Validation("Settings.InvalidBoolean", $"Setting '{key}' must be 'true' or 'false'.");
                    }
                }
            }
        }

        return null;
    }
}
