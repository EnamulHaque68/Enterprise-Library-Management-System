using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class BarcodesController : BaseApiController
{
    private readonly IBarcodeService _barcodeService;

    public BarcodesController(IBarcodeService barcodeService)
    {
        _barcodeService = barcodeService;
    }

    [HttpGet("{barcode}")]
    [HasPermission(Permissions.Barcodes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBarcodeDetails([FromRoute] string barcode, CancellationToken cancellationToken)
    {
        var result = await _barcodeService.GetBarcodeDetailsAsync(barcode, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("assign")]
    [HasPermission(Permissions.Barcodes.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignBarcode([FromBody] AssignBarcodeRequest request, CancellationToken cancellationToken)
    {
        var result = await _barcodeService.AssignBarcodeAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{barcode}/print-label")]
    [HasPermission(Permissions.Barcodes.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateBarcodeLabel([FromRoute] string barcode, CancellationToken cancellationToken)
    {
        var result = await _barcodeService.GenerateBarcodeLabelAsync(barcode, cancellationToken);
        return HandleResult(result);
    }
}
