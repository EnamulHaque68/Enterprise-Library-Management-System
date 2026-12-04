using Microsoft.AspNetCore.Authorization;

namespace LMS.BuildingBlocks.Authorization.Requirements;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}
