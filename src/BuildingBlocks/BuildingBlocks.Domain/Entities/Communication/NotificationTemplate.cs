namespace LMS.BuildingBlocks.Domain.Entities.Communication;

public class NotificationTemplate : BaseTenantEntity
{
    public string TemplateCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Channel { get; set; } = "Email"; // Email, InApp, SMS
    public string SubjectTemplate { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public NotificationTemplate() { }

    public NotificationTemplate(Guid id, Guid? tenantId, string code, string name, string channel, string subject, string body, bool isActive = true)
    {
        Id = id;
        TenantId = tenantId ?? Guid.Empty;
        TemplateCode = code;
        Name = name;
        Channel = channel;
        SubjectTemplate = subject;
        BodyTemplate = body;
        IsActive = isActive;
    }
}
