using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Integrations;

public class IntegrationConfiguration : BaseTenantEntity
{
    public string IntegrationType { get; set; } = string.Empty; // BarcodeScanner, EmailProvider, SmsGateway, PaymentGateway, MetadataProvider, Webhooks
    public string Name { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty; // KeyboardWedge, SMTP, SendGrid, Twilio, Stripe, OpenLibrary, GenericWebhook
    public bool IsEnabled { get; set; }
    public string? BaseUrl { get; set; }
    public string? ApiKeyMasked { get; set; }
    public string? EncryptedSecret { get; set; }
    public string? ConfigurationJson { get; set; }

    public string HealthStatus { get; set; } = "Unknown"; // Healthy, Degraded, Error, Unknown
    public DateTime? LastHealthCheckUtc { get; set; }
    public DateTime? LastExecutionUtc { get; set; }
    public string? LastExecutionStatus { get; set; }

    public ICollection<IntegrationExecutionLog> ExecutionLogs { get; set; } = new List<IntegrationExecutionLog>();

    public IntegrationConfiguration() : base() { }
    public IntegrationConfiguration(Guid tenantId) : base(tenantId) { }
    public IntegrationConfiguration(Guid id, Guid tenantId) : base(id, tenantId) { }
}
