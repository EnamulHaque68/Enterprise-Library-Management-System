namespace LMS.BuildingBlocks.Domain.Entities.Identity;

public class Permission : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Permission() : base() { }
    public Permission(Guid id) : base(id) { }
}
