using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Audit;

public interface IAuditService
{
    Task<Result<AuditPagedResultDto>> GetAuditLogsAsync(AuditFilterRequest request, CancellationToken ct = default);
    Task<Result<AuditLogDto>> GetAuditLogByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<UserActivitySummaryDto>> GetUserActivitySummaryAsync(Guid userId, CancellationToken ct = default);
    Task<Result<EntityActivityHistoryDto>> GetEntityActivityHistoryAsync(string entityType, string entityId, CancellationToken ct = default);
    Task<Result<Guid>> RecordAuditLogAsync(CreateAuditLogRequest request, CancellationToken ct = default);
    Task<Result<byte[]>> ExportAuditLogsToCsvAsync(AuditFilterRequest request, CancellationToken ct = default);
}
