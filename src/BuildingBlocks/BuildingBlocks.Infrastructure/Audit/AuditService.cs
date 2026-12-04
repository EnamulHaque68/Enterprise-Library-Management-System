using System.Text.Json;
using System.Text.Json.Nodes;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Audit;

public class AuditService : IAuditService
{
    private readonly LmsDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AuditService> _logger;

    private static readonly HashSet<string> SensitiveKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "passwordhash", "secret", "token", "accesstoken", "refreshtoken",
        "apikey", "privatekey", "clientsecret", "credential"
    };

    public AuditService(
        LmsDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        ILogger<AuditService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    private Guid CurrentTenantId => _tenantContext.TenantId ?? Guid.Empty;

    private bool IsPlatformAdmin =>
        string.Equals(_currentUser.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(_currentUser.Role, "PlatformAdmin", StringComparison.OrdinalIgnoreCase) ||
        _currentUser.Permissions.Contains(Permissions.Platform.Manage);

    public async Task<Result<AuditPagedResultDto>> GetAuditLogsAsync(AuditFilterRequest request, CancellationToken ct = default)
    {
        var query = _dbContext.AuditLogs.AsNoTracking();

        if (!IsPlatformAdmin)
        {
            query = query.Where(a => a.TenantId == CurrentTenantId);
        }
        else if (request.SearchTerm != null && Guid.TryParse(request.SearchTerm, out var explicitTenantId))
        {
            query = query.Where(a => a.TenantId == explicitTenantId);
        }

        if (request.FromUtc.HasValue)
            query = query.Where(a => a.TimestampUtc >= request.FromUtc.Value);

        if (request.ToUtc.HasValue)
            query = query.Where(a => a.TimestampUtc <= request.ToUtc.Value);

        if (request.UserId.HasValue)
            query = query.Where(a => a.UserId == request.UserId.Value);

        if (!string.IsNullOrWhiteSpace(request.UserName))
            query = query.Where(a => a.UserName != null && a.UserName.Contains(request.UserName));

        if (!string.IsNullOrWhiteSpace(request.Action))
            query = query.Where(a => a.Action == request.Action);

        if (!string.IsNullOrWhiteSpace(request.EntityType))
            query = query.Where(a => a.EntityType == request.EntityType);

        if (!string.IsNullOrWhiteSpace(request.EntityId))
            query = query.Where(a => a.EntityId == request.EntityId);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(a =>
                (a.UserName != null && a.UserName.Contains(term)) ||
                a.EntityType.Contains(term) ||
                a.EntityId.Contains(term) ||
                a.Action.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        var pagedItems = await query
            .OrderByDescending(a => a.TimestampUtc)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(ct);

        var dtos = pagedItems.Select(MapToDto).ToList();

        var result = new AuditPagedResultDto
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        return Result.Success(result);
    }

    public async Task<Result<AuditLogDto>> GetAuditLogByIdAsync(Guid id, CancellationToken ct = default)
    {
        var query = _dbContext.AuditLogs.AsNoTracking();

        if (!IsPlatformAdmin)
        {
            query = query.Where(a => a.TenantId == CurrentTenantId);
        }

        var log = await query.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (log == null)
        {
            return Result.Failure<AuditLogDto>(
                Error.NotFound("AuditLog.NotFound", $"Audit log with ID '{id}' was not found."));
        }

        return Result.Success(MapToDto(log));
    }

    public async Task<Result<UserActivitySummaryDto>> GetUserActivitySummaryAsync(Guid userId, CancellationToken ct = default)
    {
        var query = _dbContext.AuditLogs
            .AsNoTracking()
            .Where(a => a.UserId == userId);

        if (!IsPlatformAdmin)
        {
            query = query.Where(a => a.TenantId == CurrentTenantId);
        }

        var logs = await query
            .OrderByDescending(a => a.TimestampUtc)
            .Take(50)
            .ToListAsync(ct);

        var totalCount = await query.CountAsync(ct);
        var lastActivity = logs.FirstOrDefault()?.TimestampUtc;
        var userName = logs.FirstOrDefault()?.UserName ?? "Unknown";

        var actionBreakdown = logs
            .GroupBy(a => a.Action)
            .ToDictionary(g => g.Key, g => g.Count());

        var summary = new UserActivitySummaryDto
        {
            UserId = userId,
            UserName = userName,
            TotalActionsCount = totalCount,
            LastActivityUtc = lastActivity,
            ActionBreakdown = actionBreakdown,
            RecentActivities = logs.Take(10).Select(MapToDto).ToList()
        };

        return Result.Success(summary);
    }

    public async Task<Result<EntityActivityHistoryDto>> GetEntityActivityHistoryAsync(string entityType, string entityId, CancellationToken ct = default)
    {
        var query = _dbContext.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityType == entityType && a.EntityId == entityId);

        if (!IsPlatformAdmin)
        {
            query = query.Where(a => a.TenantId == CurrentTenantId);
        }

        var logs = await query
            .OrderByDescending(a => a.TimestampUtc)
            .ToListAsync(ct);

        var history = new EntityActivityHistoryDto
        {
            EntityType = entityType,
            EntityId = entityId,
            TotalChangesCount = logs.Count,
            FirstRecordedUtc = logs.LastOrDefault()?.TimestampUtc,
            LastRecordedUtc = logs.FirstOrDefault()?.TimestampUtc,
            Timeline = logs.Select(MapToDto).ToList()
        };

        return Result.Success(history);
    }

    public async Task<Result<Guid>> RecordAuditLogAsync(CreateAuditLogRequest request, CancellationToken ct = default)
    {
        var log = new AuditLog
        {
            TenantId = CurrentTenantId != Guid.Empty ? CurrentTenantId : (Guid?)null,
            UserId = request.UserId ?? _currentUser.UserId,
            UserName = request.UserName ?? _currentUser.Username ?? "System",
            Action = request.Action,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            OldValuesJson = MaskSensitiveData(request.OldValuesJson),
            NewValuesJson = MaskSensitiveData(request.NewValuesJson),
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
            TimestampUtc = DateTime.UtcNow
        };

        await _dbContext.AuditLogs.AddAsync(log, ct);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("AuditLog recorded: {Action} on {EntityType}:{EntityId} by User {UserName}",
            log.Action, log.EntityType, log.EntityId, log.UserName);

        return Result.Success(log.Id);
    }

    public async Task<Result<byte[]>> ExportAuditLogsToCsvAsync(AuditFilterRequest request, CancellationToken ct = default)
    {
        request.PageNumber = 1;
        request.PageSize = 10000;

        var pagedResult = await GetAuditLogsAsync(request, ct);
        if (!pagedResult.IsSuccess)
        {
            return Result.Failure<byte[]>(pagedResult.Error);
        }

        var headers = new List<string>
        {
            "AuditId", "TimestampUtc", "UserName", "Action", "EntityType", "EntityId", "IpAddress"
        };

        var dataRows = pagedResult.Value.Items.Select(item => new List<string>
        {
            item.Id.ToString(),
            item.TimestampUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            item.UserName ?? "N/A",
            item.Action,
            item.EntityType,
            item.EntityId,
            item.IpAddress ?? "N/A"
        });

        var bytes = CsvHelperUtility.WriteCsv(headers, dataRows);
        return Result.Success(bytes);
    }

    private AuditLogDto MapToDto(AuditLog a)
    {
        return new AuditLogDto
        {
            Id = a.Id,
            TenantId = a.TenantId,
            UserId = a.UserId,
            UserName = a.UserName,
            Action = a.Action,
            EntityType = a.EntityType,
            EntityId = a.EntityId,
            OldValuesJson = MaskSensitiveData(a.OldValuesJson),
            NewValuesJson = MaskSensitiveData(a.NewValuesJson),
            IpAddress = a.IpAddress,
            UserAgent = a.UserAgent,
            TimestampUtc = a.TimestampUtc
        };
    }

    private static string? MaskSensitiveData(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return json;

        try
        {
            var node = JsonNode.Parse(json);
            if (node is JsonObject obj)
            {
                MaskJsonObject(obj);
                return obj.ToJsonString();
            }
            return json;
        }
        catch
        {
            return json;
        }
    }

    private static void MaskJsonObject(JsonObject obj)
    {
        foreach (var property in obj.ToList())
        {
            if (SensitiveKeys.Contains(property.Key))
            {
                obj[property.Key] = "***REDACTED***";
            }
            else if (property.Value is JsonObject childObj)
            {
                MaskJsonObject(childObj);
            }
        }
    }
}
