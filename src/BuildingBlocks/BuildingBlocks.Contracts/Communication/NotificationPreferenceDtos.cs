namespace LMS.BuildingBlocks.Contracts.Communication;

public class NotificationPreferenceDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool InAppEnabled { get; set; }
    public bool EmailEnabled { get; set; }
    public bool IsMandatory { get; set; }
}

public class UpdateNotificationPreferenceRequest
{
    public string Category { get; set; } = string.Empty;
    public bool InAppEnabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = true;
}

public class BatchUpdatePreferencesRequest
{
    public List<UpdateNotificationPreferenceRequest> Preferences { get; set; } = new();
}
