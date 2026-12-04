namespace LMS.BuildingBlocks.Domain.Entities;

public abstract class BaseEntity : Entity
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedAtUtc { get; set; }
    public string? LastModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    protected BaseEntity(Guid id) : base(id)
    {
    }

    protected BaseEntity() : base()
    {
    }
}
