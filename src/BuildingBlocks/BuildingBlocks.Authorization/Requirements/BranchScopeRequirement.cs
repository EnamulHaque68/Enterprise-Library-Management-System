using Microsoft.AspNetCore.Authorization;

namespace LMS.BuildingBlocks.Authorization.Requirements;

public class BranchScopeRequirement : IAuthorizationRequirement
{
    public bool AllowAllBranchesForAdmin { get; }

    public BranchScopeRequirement(bool allowAllBranchesForAdmin = true)
    {
        AllowAllBranchesForAdmin = allowAllBranchesForAdmin;
    }
}
