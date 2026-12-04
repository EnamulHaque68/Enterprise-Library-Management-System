using LMS.BuildingBlocks.Domain.Entities;

namespace LMS.BuildingBlocks.Domain.Entities.Digital;

public class DigitalAccessLog : BaseTenantEntity
{
    public Guid DigitalResourceId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? MemberId { get; set; }
    public DateTime AccessTimeUtc { get; set; } = DateTime.UtcNow;
    public string Action { get; set; } = "View"; // View, Download, Stream, Preview
    public string Outcome { get; set; } = "Success"; // Success, Denied, Expired, Revoked
    public string? DenialReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DigitalAccessLog() : base() { }
    public DigitalAccessLog(Guid id, Guid tenantId) : base(id, tenantId) { }
    public DigitalAccessLog(Guid tenantId) : base(tenantId) { }
}
