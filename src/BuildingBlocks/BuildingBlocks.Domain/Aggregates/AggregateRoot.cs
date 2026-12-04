namespace LMS.BuildingBlocks.Domain.Aggregates;

public abstract class AggregateRoot : AggregateRoot<Guid>
{
    protected AggregateRoot(Guid id) : base(id)
    {
    }

    protected AggregateRoot() : base(Guid.NewGuid())
    {
    }
}
