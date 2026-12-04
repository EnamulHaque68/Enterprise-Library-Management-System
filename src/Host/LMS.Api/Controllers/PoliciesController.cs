using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/policies")]
public class PoliciesController : BaseApiController
{
    private readonly ILibraryPolicyService _policyService;

    public PoliciesController(ILibraryPolicyService policyService)
    {
        _policyService = policyService;
    }

    [HttpGet]
    [HasPermission(Permissions.Policies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPolicy([FromQuery] Guid? branchId, CancellationToken ct)
    {
        var result = await _policyService.GetPolicyAsync(branchId, ct);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Policies.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePolicy(
        [FromBody] UpdateLibraryPolicyRequest request,
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _policyService.UpdatePolicyAsync(request, branchId, ct);
        return HandleResult(result);
    }
}
