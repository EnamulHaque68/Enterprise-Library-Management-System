namespace LMS.BuildingBlocks.Contracts.Communication;

public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? SentAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public string? ReferenceId { get; set; }
    public string? NavigationUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class NotificationFilterRequest
{
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public string? Type { get; set; }
    public string? Channel { get; set; }
    public string? Status { get; set; }
    public bool? IsRead { get; set; }
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class CreateNotificationRequest
{
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public string Type { get; set; } = "DueReminder";
    public string Channel { get; set; } = "InApp";
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? ReferenceId { get; set; }
    public string? NavigationUrl { get; set; }
}

public class DispatchNotificationRequest
{
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public string Type { get; set; } = "DueReminder";
    public string TemplateCode { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public Dictionary<string, string> Variables { get; set; } = new();
    public string? ReferenceId { get; set; }
    public string? NavigationUrl { get; set; }
    public string? PreferredChannel { get; set; } // If null, honors preferences
}

public class NotificationSummaryDto
{
    public int TotalCount { get; set; }
    public int UnreadCount { get; set; }
    public int PendingCount { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
}

public class NotificationUnreadCountDto
{
    public int UnreadCount { get; set; }
}
