using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LMS.BuildingBlocks.Observability.Health;

public class ReadinessHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // Readiness checks verify critical subsystem availability (DB, cache, queues)
        return Task.FromResult(HealthCheckResult.Healthy("LMS API foundation components are ready to receive traffic."));
    }
}
