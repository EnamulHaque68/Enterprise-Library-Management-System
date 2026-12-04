namespace LMS.BuildingBlocks.Domain.Entities.Communication;

public class NotificationPreference : BaseTenantEntity
{
    public Guid UserId { get; set; }
    public string Category { get; set; } = string.Empty; // Circulation, Reservations, Fines, Membership, System, Procurement
    public bool InAppEnabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = true;
    public bool IsMandatory { get; set; } = false;

    public NotificationPreference() { }

    public NotificationPreference(Guid id, Guid? tenantId, Guid userId, string category, bool inAppEnabled, bool emailEnabled, bool isMandatory = false)
    {
        Id = id;
        TenantId = tenantId ?? Guid.Empty;
        UserId = userId;
        Category = category;
        InAppEnabled = inAppEnabled;
        EmailEnabled = emailEnabled;
        IsMandatory = isMandatory;
    }
}
