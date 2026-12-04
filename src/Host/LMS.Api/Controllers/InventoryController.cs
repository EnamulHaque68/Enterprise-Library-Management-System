using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class InventoryController : BaseApiController
{
    private readonly IInventoryTransactionService _inventoryService;

    public InventoryController(IInventoryTransactionService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("transactions")]
    [HasPermission(Permissions.Inventory.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions([FromQuery] InventoryTransactionFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetTransactionsAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("adjustments")]
    [HasPermission(Permissions.Inventory.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordAdjustment([FromBody] CreateInventoryAdjustmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.RecordAdjustmentAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("summary")]
    [HasPermission(Permissions.Inventory.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInventorySummary(CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetInventorySummaryAsync(cancellationToken);
        return HandleResult(result);
    }
}
