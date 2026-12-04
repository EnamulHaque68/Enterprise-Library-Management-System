using LMS.BuildingBlocks.Domain.Events;

namespace LMS.BuildingBlocks.Messaging.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
