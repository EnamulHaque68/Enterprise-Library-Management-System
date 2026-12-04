using LMS.BuildingBlocks.Common.Pagination;

namespace LMS.BuildingBlocks.Contracts.Integrations;

public class IntegrationConfigurationDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string IntegrationType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string? BaseUrl { get; set; }
    public string? ApiKeyMasked { get; set; }
    public bool HasSecret { get; set; }
    public string? ConfigurationJson { get; set; }
    public string HealthStatus { get; set; } = "Unknown";
    public DateTime? LastHealthCheckUtc { get; set; }
    public DateTime? LastExecutionUtc { get; set; }
    public string? LastExecutionStatus { get; set; }
}

public class UpdateIntegrationConfigRequest
{
    public bool IsEnabled { get; set; }
    public string? BaseUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? Secret { get; set; }
    public string? ConfigurationJson { get; set; }
}

public class IntegrationExecutionLogDto
{
    public Guid Id { get; set; }
    public Guid IntegrationConfigurationId { get; set; }
    public string IntegrationType { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? PayloadSummary { get; set; }
    public bool IsSuccess { get; set; }
    public int? ResponseStatusCode { get; set; }
    public string? ResponseSummary { get; set; }
    public long DurationMs { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime ExecutedAtUtc { get; set; }
}

public class TestIntegrationResultDto
{
    public bool IsSuccess { get; set; }
    public string HealthStatus { get; set; } = "Unknown";
    public int? ResponseStatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long DurationMs { get; set; }
}

public class ExternalBookMetadataDto
{
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public List<string> Authors { get; set; } = new();
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public string? Description { get; set; }
    public string? CoverUrl { get; set; }
    public int? PageCount { get; set; }
    public string? Language { get; set; }
    public List<string> Categories { get; set; } = new();
}

public class WebhookDispatchPayload
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public string EventType { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public Guid TenantId { get; set; }
    public object? Data { get; set; }
}
