using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Middleware;
using LMS.BuildingBlocks.MultiTenancy.Resolvers;
using LMS.BuildingBlocks.MultiTenancy.Services;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.MultiTenancy;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksMultiTenancy(this IServiceCollection services)
    {
        // Tenant Context & Storage
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddSingleton<ITenantStore, DefaultTenantStore>();

        // Resolvers
        services.AddTransient<JwtClaimTenantResolver>();
        services.AddTransient<HostTenantResolver>();
        services.AddTransient<HeaderTenantResolver>();

        // Primary Composite Resolver
        services.AddScoped<ITenantResolver>(sp =>
        {
            var resolvers = new ITenantResolver[]
            {
                sp.GetRequiredService<JwtClaimTenantResolver>(),
                sp.GetRequiredService<HostTenantResolver>(),
                sp.GetRequiredService<HeaderTenantResolver>()
            };
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CompositeTenantResolver>>();
            return new CompositeTenantResolver(resolvers, logger);
        });

        // Background Worker Scope & Cache Key Generator
        services.AddSingleton<ITenantScopeExecutor, TenantScopeExecutor>();
        services.AddScoped<ITenantCacheKeyGenerator, TenantCacheKeyGenerator>();

        return services;
    }

    public static IApplicationBuilder UseMultiTenancy(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TenantResolutionMiddleware>();
    }
}
