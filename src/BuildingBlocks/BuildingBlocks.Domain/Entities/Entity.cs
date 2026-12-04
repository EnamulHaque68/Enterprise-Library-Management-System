namespace LMS.BuildingBlocks.Domain.Entities;

public abstract class Entity : Entity<Guid>
{
    protected Entity(Guid id) : base(id)
    {
    }

    protected Entity() : base(Guid.NewGuid())
    {
    }
}
