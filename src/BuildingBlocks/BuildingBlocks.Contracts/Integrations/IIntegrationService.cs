using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Integrations;

public interface IIntegrationService
{
    Task<Result<List<IntegrationConfigurationDto>>> GetConfigurationsAsync(CancellationToken ct = default);
    Task<Result<IntegrationConfigurationDto>> GetConfigurationByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<IntegrationConfigurationDto>> UpdateConfigurationAsync(Guid id, UpdateIntegrationConfigRequest request, CancellationToken ct = default);
    Task<Result<TestIntegrationResultDto>> TestIntegrationAsync(Guid id, CancellationToken ct = default);
    Task<Result<PagedList<IntegrationExecutionLogDto>>> GetExecutionLogsAsync(Guid? configurationId = null, int pageNumber = 1, int pageSize = 50, CancellationToken ct = default);
    Task<Result<ExternalBookMetadataDto>> LookupBookMetadataByIsbnAsync(string isbn, CancellationToken ct = default);
    Task<Result<bool>> DispatchWebhookAsync(string eventType, object eventData, CancellationToken ct = default);
}
