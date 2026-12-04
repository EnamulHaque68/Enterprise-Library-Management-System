using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/organization")]
public class OrganizationController : BaseApiController
{
    private readonly IOrganizationHierarchyService _hierarchyService;

    public OrganizationController(IOrganizationHierarchyService hierarchyService)
    {
        _hierarchyService = hierarchyService;
    }

    [HttpGet("hierarchy")]
    [HasPermission(Permissions.Organization.ViewHierarchy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHierarchy(CancellationToken cancellationToken)
    {
        var result = await _hierarchyService.GetHierarchyAsync(cancellationToken);
        return HandleResult(result);
    }
}
