using LMS.BuildingBlocks.Observability.Correlation;
using LMS.BuildingBlocks.Observability.Health;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.Observability;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksObservability(this IServiceCollection services)
    {
        services.AddScoped<ICorrelationIdAccessor, CorrelationIdAccessor>();
        services.AddHealthChecks()
            .AddCheck<LivenessHealthCheck>("live", tags: ["live"])
            .AddCheck<ReadinessHealthCheck>("ready", tags: ["ready"]);

        return services;
    }

    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
    {
        return app.UseMiddleware<CorrelationIdMiddleware>();
    }
}
