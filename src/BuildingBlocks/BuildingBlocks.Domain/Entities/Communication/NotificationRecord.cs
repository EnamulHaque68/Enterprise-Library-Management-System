namespace LMS.BuildingBlocks.Domain.Entities.Communication;

public class NotificationRecord : BaseTenantEntity
{
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public string Type { get; set; } = "DueReminder"; // DueReminder, OverdueNotice, HoldAvailable, HoldExpiring, FineAlert, PaymentReceipt, MembershipExpiring, SystemAlert, ProcurementAlert
    public string Channel { get; set; } = "InApp"; // InApp, Email, SMS
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Sent, Failed
    public DateTime? SentAtUtc { get; set; }
    public string? ErrorMessage { get; set; }

    public bool IsRead { get; set; } = false;
    public DateTime? ReadAtUtc { get; set; }
    public string? ReferenceId { get; set; }
    public string? NavigationUrl { get; set; }

    public NotificationRecord() { }

    public NotificationRecord(Guid id, Guid? tenantId)
    {
        Id = id;
        TenantId = tenantId ?? Guid.Empty;
    }

    public void MarkAsRead()
    {
        IsRead = true;
        ReadAtUtc = DateTime.UtcNow;
    }
}
