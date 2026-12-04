using LMS.BuildingBlocks.Contracts.Communication;

namespace LMS.BuildingBlocks.Infrastructure.Communication;

public class NullRealtimeNotifier : IRealtimeNotifier
{
    public Task SendToUserAsync(Guid userId, string method, object arg, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task SendToTenantAsync(Guid tenantId, string method, object arg, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
