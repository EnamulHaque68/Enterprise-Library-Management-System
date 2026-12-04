using Microsoft.AspNetCore.Authorization;

namespace LMS.BuildingBlocks.Authorization.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class HasPermissionAttribute : AuthorizeAttribute
{
    public string Permission { get; }

    public HasPermissionAttribute(string permission)
        : base(policy: permission)
    {
        Permission = permission;
    }
}
