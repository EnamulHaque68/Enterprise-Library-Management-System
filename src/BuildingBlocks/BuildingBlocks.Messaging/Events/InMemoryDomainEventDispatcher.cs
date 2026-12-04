using LMS.BuildingBlocks.Domain.Events;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Messaging.Events;

public class InMemoryDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<InMemoryDomainEventDispatcher> _logger;

    public InMemoryDomainEventDispatcher(ILogger<InMemoryDomainEventDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            await DispatchAsync(domainEvent, cancellationToken);
        }
    }

    public Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Dispatched domain event {EventType} (ID: {EventId}) occurred at {OccurredOn}",
            domainEvent.GetType().Name, domainEvent.EventId, domainEvent.OccurredOnUtc);

        return Task.CompletedTask;
    }
}
