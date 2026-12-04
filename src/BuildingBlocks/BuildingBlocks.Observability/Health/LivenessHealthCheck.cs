using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LMS.BuildingBlocks.Observability.Health;

public class LivenessHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy("LMS API is alive and responsive."));
    }
}
