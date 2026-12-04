namespace LMS.BuildingBlocks.Contracts.Tenancy;

public interface ITenantScopeExecutor
{
    Task ExecuteInTenantScopeAsync(Guid tenantId, Func<IServiceProvider, Task> action, CancellationToken cancellationToken = default);
    Task<TResult> ExecuteInTenantScopeAsync<TResult>(Guid tenantId, Func<IServiceProvider, Task<TResult>> action, CancellationToken cancellationToken = default);
    Task ExecuteWithBypassAsync(Func<IServiceProvider, Task> action, CancellationToken cancellationToken = default);
    Task<TResult> ExecuteWithBypassAsync<TResult>(Func<IServiceProvider, Task<TResult>> action, CancellationToken cancellationToken = default);
}
