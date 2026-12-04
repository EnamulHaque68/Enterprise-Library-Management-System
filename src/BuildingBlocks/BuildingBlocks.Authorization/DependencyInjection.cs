using LMS.BuildingBlocks.Authorization.Handlers;
using LMS.BuildingBlocks.Authorization.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.Authorization;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksAuthorization(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationHandler, BranchScopeAuthorizationHandler>();
        return services;
    }
}
