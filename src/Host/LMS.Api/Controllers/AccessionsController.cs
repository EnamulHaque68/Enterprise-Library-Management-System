using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class AccessionsController : BaseApiController
{
    private readonly IAccessionService _accessionService;

    public AccessionsController(IAccessionService accessionService)
    {
        _accessionService = accessionService;
    }

    [HttpGet]
    [HasPermission(Permissions.Accessions.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccessions([FromQuery] AccessionFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _accessionService.GetPagedAccessionsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-number/{accessionNumber}")]
    [HasPermission(Permissions.Accessions.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByNumber([FromRoute] string accessionNumber, CancellationToken cancellationToken)
    {
        var result = await _accessionService.GetAccessionByNumberAsync(accessionNumber, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("generate-number")]
    [HasPermission(Permissions.Accessions.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateNumber([FromBody] GenerateAccessionNumberRequest request, CancellationToken cancellationToken)
    {
        var result = await _accessionService.GenerateAccessionNumberAsync(request.Prefix, request.Year, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accessions.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterAccession([FromBody] RegisterAccessionRequest request, CancellationToken cancellationToken)
    {
        var result = await _accessionService.RegisterAccessionAsync(request, cancellationToken);
        return HandleResult(result);
    }
}
