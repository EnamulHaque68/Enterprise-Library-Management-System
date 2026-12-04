using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class StocktakesController : BaseApiController
{
    private readonly IStocktakeService _stocktakeService;

    public StocktakesController(IStocktakeService stocktakeService)
    {
        _stocktakeService = stocktakeService;
    }

    [HttpGet]
    [HasPermission(Permissions.Stocktakes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStocktakes([FromQuery] StocktakeFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.GetStocktakesAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Stocktakes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Stocktakes.Manage)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateStocktake([FromBody] CreateStocktakeRequest request, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.CreateStocktakeAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/items")]
    [HasPermission(Permissions.Stocktakes.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ScanItem([FromRoute] Guid id, [FromBody] ScanStocktakeItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.ScanItemAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/discrepancies")]
    [HasPermission(Permissions.Stocktakes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDiscrepancies([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.GetDiscrepanciesAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/finalize")]
    [HasPermission(Permissions.Stocktakes.Finalize)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FinalizeStocktake([FromRoute] Guid id, [FromBody] FinalizeStocktakeRequest request, CancellationToken cancellationToken)
    {
        var result = await _stocktakeService.FinalizeStocktakeAsync(id, request, cancellationToken);
        return HandleResult(result);
    }
}
