using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Integrations;

public class IntegrationExecutionLog : BaseTenantEntity
{
    public Guid IntegrationConfigurationId { get; set; }
    public string IntegrationType { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? PayloadSummary { get; set; }
    public bool IsSuccess { get; set; }
    public int? ResponseStatusCode { get; set; }
    public string? ResponseSummary { get; set; }
    public long DurationMs { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime ExecutedAtUtc { get; set; } = DateTime.UtcNow;

    public IntegrationConfiguration? IntegrationConfiguration { get; set; }

    public IntegrationExecutionLog() : base() { }
    public IntegrationExecutionLog(Guid tenantId) : base(tenantId) { }
    public IntegrationExecutionLog(Guid id, Guid tenantId) : base(id, tenantId) { }
}
