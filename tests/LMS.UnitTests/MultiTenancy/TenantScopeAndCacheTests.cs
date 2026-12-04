using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Services;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LMS.UnitTests.MultiTenancy;

public class TenantScopeAndCacheTests
{
    [Fact]
    public async Task TenantScopeExecutor_ExecutesInTenantScope_AndSetsTenantContext()
    {
        var services = new ServiceCollection();
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantScopeExecutor, TenantScopeExecutor>();

        var provider = services.BuildServiceProvider();
        var executor = provider.GetRequiredService<ITenantScopeExecutor>();
        var targetTenantId = Guid.NewGuid();

        await executor.ExecuteInTenantScopeAsync(targetTenantId, async sp =>
        {
            var scopedContext = sp.GetRequiredService<ITenantContext>();
            scopedContext.IsResolved.Should().BeTrue();
            scopedContext.TenantId.Should().Be(targetTenantId);
            scopedContext.ResolutionSource.Should().Be("BackgroundWorkerScope");
            await Task.CompletedTask;
        });
    }

    [Fact]
    public async Task TenantScopeExecutor_ReturnsResult_FromTenantScope()
    {
        var services = new ServiceCollection();
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantScopeExecutor, TenantScopeExecutor>();

        var provider = services.BuildServiceProvider();
        var executor = provider.GetRequiredService<ITenantScopeExecutor>();
        var targetTenantId = Guid.NewGuid();

        var result = await executor.ExecuteInTenantScopeAsync(targetTenantId, async sp =>
        {
            var scopedContext = sp.GetRequiredService<ITenantContext>();
            await Task.Delay(5);
            return $"Processed for {scopedContext.TenantId}";
        });

        result.Should().Be($"Processed for {targetTenantId}");
    }

    [Fact]
    public async Task TenantScopeExecutor_ExecutesWithBypass_EnablesBypassInScope()
    {
        var services = new ServiceCollection();
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantScopeExecutor, TenantScopeExecutor>();

        var provider = services.BuildServiceProvider();
        var executor = provider.GetRequiredService<ITenantScopeExecutor>();

        await executor.ExecuteWithBypassAsync(async sp =>
        {
            var scopedContext = sp.GetRequiredService<ITenantContext>();
            scopedContext.IsBypassEnabled.Should().BeTrue();
            await Task.CompletedTask;
        });
    }

    [Fact]
    public void TenantCacheKeyGenerator_GeneratesTenantPrefixedKey_WhenTenantIsResolved()
    {
        var context = new TenantContext();
        var tenantId = Guid.NewGuid();
        context.SetTenant(tenantId, "COLLEGE", "City College");

        var generator = new TenantCacheKeyGenerator(context);
        var key = generator.GenerateKey("Categories", "TopLevel");

        key.Should().Be($"tenant:{tenantId}:categories:TopLevel");
    }

    [Fact]
    public void TenantCacheKeyGenerator_GeneratesGlobalPrefixedKey_WhenTenantIsNotResolved()
    {
        var context = new TenantContext();
        var generator = new TenantCacheKeyGenerator(context);

        var key = generator.GenerateKey("PlatformSettings", "Theme");

        key.Should().Be("global:platformsettings:Theme");
    }

    [Fact]
    public void TenantCacheKeyGenerator_IsolatesKeys_AcrossDifferentTenants()
    {
        var context = new TenantContext();
        var generator = new TenantCacheKeyGenerator(context);

        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var keyA = generator.GenerateTenantKey(tenantA, "book:isbn:9780132350884");
        var keyB = generator.GenerateTenantKey(tenantB, "book:isbn:9780132350884");

        keyA.Should().Be($"tenant:{tenantA}:book:isbn:9780132350884");
        keyB.Should().Be($"tenant:{tenantB}:book:isbn:9780132350884");
        keyA.Should().NotBe(keyB);
    }
}
