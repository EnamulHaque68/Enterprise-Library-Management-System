using System.Security.Claims;
using LMS.BuildingBlocks.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.Authorization.Handlers;

/// <summary>
/// Enforces branch-level scope isolation when an endpoint specifies a branchId route or query parameter.
/// </summary>
public class BranchScopeAuthorizationHandler : AuthorizationHandler<BranchScopeRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BranchScopeAuthorizationHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        BranchScopeRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        var isPrivilegedAdmin = context.User.IsInRole("SuperAdmin")
            || context.User.IsInRole("PlatformAdmin")
            || context.User.IsInRole("InstitutionAdmin");

        if (requirement.AllowAllBranchesForAdmin && isPrivilegedAdmin)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var userBranchId = context.User.FindFirst("branch_id")?.Value
            ?? context.User.FindFirst("branchId")?.Value;

        // Users without a branch restriction claim can proceed when no explicit branch parameter is targeted
        var httpContext = _httpContextAccessor.HttpContext;
        var requestedBranchId = httpContext?.Request.RouteValues["branchId"]?.ToString()
            ?? httpContext?.Request.Query["branchId"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(requestedBranchId) ||
            string.IsNullOrWhiteSpace(userBranchId) ||
            string.Equals(userBranchId, requestedBranchId, StringComparison.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
