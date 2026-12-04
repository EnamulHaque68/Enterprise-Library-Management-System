using LMS.BuildingBlocks.Common.Timing;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksCommon(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
