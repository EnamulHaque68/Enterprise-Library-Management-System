using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.MultiTenancy.Services;

public class TenantScopeExecutor : ITenantScopeExecutor
{
    private readonly IServiceScopeFactory _scopeFactory;

    public TenantScopeExecutor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task ExecuteInTenantScopeAsync(
        Guid tenantId, 
        Func<IServiceProvider, Task> action, 
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var tenantContext = scope.ServiceProvider.GetRequiredService<TenantContext>();
        var tenantStore = scope.ServiceProvider.GetService<ITenantStore>();

        var tenantInfo = tenantStore != null ? await tenantStore.GetByIdAsync(tenantId, cancellationToken) : null;
        tenantContext.SetTenant(
            tenantId, 
            tenantInfo?.Code ?? "scoped-worker", 
            tenantInfo?.Name ?? "Worker Tenant", 
            tenantInfo?.InstitutionId, 
            tenantInfo?.Status ?? "Active", 
            "BackgroundWorkerScope");

        await action(scope.ServiceProvider);
    }

    public async Task<TResult> ExecuteInTenantScopeAsync<TResult>(
        Guid tenantId, 
        Func<IServiceProvider, Task<TResult>> action, 
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var tenantContext = scope.ServiceProvider.GetRequiredService<TenantContext>();
        var tenantStore = scope.ServiceProvider.GetService<ITenantStore>();

        var tenantInfo = tenantStore != null ? await tenantStore.GetByIdAsync(tenantId, cancellationToken) : null;
        tenantContext.SetTenant(
            tenantId, 
            tenantInfo?.Code ?? "scoped-worker", 
            tenantInfo?.Name ?? "Worker Tenant", 
            tenantInfo?.InstitutionId, 
            tenantInfo?.Status ?? "Active", 
            "BackgroundWorkerScope");

        return await action(scope.ServiceProvider);
    }

    public async Task ExecuteWithBypassAsync(
        Func<IServiceProvider, Task> action, 
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var tenantContext = scope.ServiceProvider.GetRequiredService<TenantContext>();
        tenantContext.EnableBypass();

        await action(scope.ServiceProvider);
    }

    public async Task<TResult> ExecuteWithBypassAsync<TResult>(
        Func<IServiceProvider, Task<TResult>> action, 
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var tenantContext = scope.ServiceProvider.GetRequiredService<TenantContext>();
        tenantContext.EnableBypass();

        return await action(scope.ServiceProvider);
    }
}
