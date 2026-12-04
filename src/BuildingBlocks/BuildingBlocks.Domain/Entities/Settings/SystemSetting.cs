namespace LMS.BuildingBlocks.Domain.Entities.Settings;

public class SystemSetting : BaseTenantEntity
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "String"; // String, Number, Boolean, Json
    public string? Description { get; set; }
    public bool IsEncrypted { get; set; }
}
