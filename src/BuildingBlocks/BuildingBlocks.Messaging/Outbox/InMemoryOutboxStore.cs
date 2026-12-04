using System.Collections.Concurrent;

namespace LMS.BuildingBlocks.Messaging.Outbox;

public class InMemoryOutboxStore : IOutboxStore
{
    private readonly ConcurrentDictionary<Guid, OutboxMessage> _store = new();

    public Task SaveAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        _store[message.Id] = message;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<OutboxMessage>> GetPendingAsync(int batchSize = 50, CancellationToken cancellationToken = default)
    {
        var pending = _store.Values
            .Where(m => m.ProcessedOnUtc == null)
            .OrderBy(m => m.OccurredOnUtc)
            .Take(batchSize)
            .ToList();

        return Task.FromResult<IReadOnlyCollection<OutboxMessage>>(pending.AsReadOnly());
    }

    public Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        if (_store.TryGetValue(messageId, out var message))
        {
            message.ProcessedOnUtc = DateTime.UtcNow;
        }

        return Task.CompletedTask;
    }

    public Task MarkAsFailedAsync(Guid messageId, string error, CancellationToken cancellationToken = default)
    {
        if (_store.TryGetValue(messageId, out var message))
        {
            message.RetryCount++;
            message.Error = error;
        }

        return Task.CompletedTask;
    }
}
