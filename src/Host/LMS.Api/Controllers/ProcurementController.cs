using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Authorization.Constants;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Procurement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/v1/procurement")]
[Authorize]
public class ProcurementController : ControllerBase
{
    private readonly IProcurementService _procurementService;

    public ProcurementController(IProcurementService procurementService)
    {
        _procurementService = procurementService;
    }

    #region Vendors

    [HttpGet("vendors")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetVendors([FromQuery] VendorFilterRequest request, CancellationToken ct)
    {
        var result = await _procurementService.GetVendorsPagedAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("vendors/{id:guid}")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetVendorById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.GetVendorByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpPost("vendors")]
    [HasPermission(Permissions.Procurement.Manage)]
    public async Task<IActionResult> CreateVendor([FromBody] CreateVendorRequest request, CancellationToken ct)
    {
        var result = await _procurementService.CreateVendorAsync(request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("Conflict", StringComparison.OrdinalIgnoreCase) || result.Error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
                return Conflict(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return CreatedAtAction(nameof(GetVendorById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("vendors/{id:guid}")]
    [HasPermission(Permissions.Procurement.Manage)]
    public async Task<IActionResult> UpdateVendor([FromRoute] Guid id, [FromBody] UpdateVendorRequest request, CancellationToken ct)
    {
        var result = await _procurementService.UpdateVendorAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpDelete("vendors/{id:guid}")]
    [HasPermission(Permissions.Procurement.Manage)]
    public async Task<IActionResult> DeactivateVendor([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.DeactivateVendorAsync(id, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return NoContent();
    }

    #endregion

    #region Acquisition / Purchase Requests

    [HttpGet("requests")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetPurchaseRequests([FromQuery] PurchaseRequestFilterRequest request, CancellationToken ct)
    {
        var result = await _procurementService.GetPurchaseRequestsPagedAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("requests/{id:guid}")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetPurchaseRequestById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.GetPurchaseRequestByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpPost("requests")]
    [HasPermission(Permissions.Procurement.Request)]
    public async Task<IActionResult> CreatePurchaseRequest([FromBody] CreatePurchaseRequestRequest request, CancellationToken ct)
    {
        var result = await _procurementService.CreatePurchaseRequestAsync(request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return CreatedAtAction(nameof(GetPurchaseRequestById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("requests/{id:guid}")]
    [HasPermission(Permissions.Procurement.Request)]
    public async Task<IActionResult> UpdatePurchaseRequest([FromRoute] Guid id, [FromBody] UpdatePurchaseRequestRequest request, CancellationToken ct)
    {
        var result = await _procurementService.UpdatePurchaseRequestAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpPost("requests/{id:guid}/review")]
    [HasPermission(Permissions.Procurement.Approve)]
    public async Task<IActionResult> ReviewPurchaseRequest([FromRoute] Guid id, [FromBody] ReviewPurchaseRequestRequest request, CancellationToken ct)
    {
        var result = await _procurementService.ReviewPurchaseRequestAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    #endregion

    #region Purchase Orders

    [HttpGet("orders")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchaseOrderFilterRequest request, CancellationToken ct)
    {
        var result = await _procurementService.GetPurchaseOrdersPagedAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("orders/{id:guid}")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetPurchaseOrderById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.GetPurchaseOrderByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpPost("orders")]
    [HasPermission(Permissions.Procurement.Order)]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request, CancellationToken ct)
    {
        var result = await _procurementService.CreatePurchaseOrderAsync(request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return CreatedAtAction(nameof(GetPurchaseOrderById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("orders/{id:guid}")]
    [HasPermission(Permissions.Procurement.Order)]
    public async Task<IActionResult> UpdatePurchaseOrder([FromRoute] Guid id, [FromBody] UpdatePurchaseOrderRequest request, CancellationToken ct)
    {
        var result = await _procurementService.UpdatePurchaseOrderAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpPost("orders/{id:guid}/submit")]
    [HasPermission(Permissions.Procurement.Order)]
    public async Task<IActionResult> SubmitPurchaseOrder([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.SubmitPurchaseOrderAsync(id, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpPost("orders/{id:guid}/approve")]
    [HasPermission(Permissions.Procurement.Approve)]
    public async Task<IActionResult> ApprovePurchaseOrder([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.ApprovePurchaseOrderAsync(id, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpPost("orders/{id:guid}/issue")]
    [HasPermission(Permissions.Procurement.Order)]
    public async Task<IActionResult> IssuePurchaseOrder([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.IssuePurchaseOrderAsync(id, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpPost("orders/{id:guid}/cancel")]
    [HasPermission(Permissions.Procurement.Order)]
    public async Task<IActionResult> CancelPurchaseOrder([FromRoute] Guid id, [FromBody] string? reason, CancellationToken ct)
    {
        var result = await _procurementService.CancelPurchaseOrderAsync(id, reason, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    #endregion

    #region Goods Receiving

    [HttpPost("orders/{id:guid}/receive")]
    [HasPermission(Permissions.Procurement.Receive)]
    public async Task<IActionResult> ReceivePurchaseOrder([FromRoute] Guid id, [FromBody] ReceivePurchaseOrderRequest request, CancellationToken ct)
    {
        var result = await _procurementService.ReceivePurchaseOrderAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return CreatedAtAction(nameof(GetGoodsReceiptById), new { id = result.Value.Id }, result.Value);
    }

    [HttpGet("receipts")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetGoodsReceipts([FromQuery] GoodsReceiptFilterRequest request, CancellationToken ct)
    {
        var result = await _procurementService.GetGoodsReceiptsPagedAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("receipts/{id:guid}")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetGoodsReceiptById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _procurementService.GetGoodsReceiptByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    #endregion

    #region Dashboard

    [HttpGet("dashboard")]
    [HasPermission(Permissions.Procurement.View)]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
    {
        var result = await _procurementService.GetDashboardSummaryAsync(ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    #endregion
}
