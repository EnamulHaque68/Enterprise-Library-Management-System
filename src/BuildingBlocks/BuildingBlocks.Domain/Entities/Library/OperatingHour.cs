namespace LMS.BuildingBlocks.Domain.Entities.Library;

public class OperatingHour : BaseTenantEntity
{
    public Guid BranchId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
    public string? SpecialNotes { get; set; }

    public Branch? Branch { get; set; }

    public OperatingHour() : base() { }
    public OperatingHour(Guid tenantId) : base(tenantId) { }
    public OperatingHour(Guid id, Guid tenantId) : base(id, tenantId) { }
}
