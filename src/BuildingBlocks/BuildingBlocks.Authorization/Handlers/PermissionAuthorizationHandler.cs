using System.Security.Claims;
using LMS.BuildingBlocks.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace LMS.BuildingBlocks.Authorization.Handlers;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        // Platform SuperAdmin has full global access bypass across all endpoints
        if (context.User.IsInRole("SuperAdmin") ||
            context.User.HasClaim(ClaimTypes.Role, "SuperAdmin") ||
            context.User.HasClaim(ClaimTypes.Role, "SUPERADMIN") ||
            context.User.IsInRole("SUPERADMIN"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var permissions = context.User.FindAll("permission").Select(c => c.Value);
        if (permissions.Contains(requirement.Permission, StringComparer.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
