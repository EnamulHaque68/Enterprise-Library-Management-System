namespace LMS.BuildingBlocks.Contracts.Communication;

public interface IRealtimeNotifier
{
    Task SendToUserAsync(Guid userId, string method, object arg, CancellationToken cancellationToken = default);
    Task SendToTenantAsync(Guid tenantId, string method, object arg, CancellationToken cancellationToken = default);
}
