namespace LMS.BuildingBlocks.Contracts.Settings;

public class SystemSettingDto
{
    public Guid Id { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "String"; // String, Number, Boolean, Json
    public string Category { get; set; } = "General"; // General, Localization, Security, FileStorage, Notification
    public string? Description { get; set; }
    public string Scope { get; set; } = "Tenant"; // Tenant, Institution, Branch
    public Guid? ScopeId { get; set; }
    public bool IsEncrypted { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}

public class BatchUpdateSettingsRequest
{
    public string Category { get; set; } = "General";
    public Dictionary<string, string> Settings { get; set; } = new();
    public string Scope { get; set; } = "Tenant";
    public Guid? ScopeId { get; set; }
}

public class EffectiveSettingsDto
{
    public string Scope { get; set; } = "Tenant";
    public Guid? BranchId { get; set; }
    public Dictionary<string, string> EffectiveValues { get; set; } = new();
    public Dictionary<string, string> Sources { get; set; } = new(); // BranchOverride, InstitutionOverride, TenantSetting, SystemDefault
}
