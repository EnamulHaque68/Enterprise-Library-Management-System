using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/library-cards")]
[Route("api/v1/librarycards")]
public class LibraryCardsController : BaseApiController
{
    private readonly ILibraryCardService _cardService;

    public LibraryCardsController(ILibraryCardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet("by-barcode/{barcode}")]
    [HasPermission(Permissions.LibraryCards.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByBarcode([FromRoute] string barcode, CancellationToken cancellationToken)
    {
        var result = await _cardService.GetCardByBarcodeAsync(barcode, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.LibraryCards.Issue)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> IssueCard([FromBody] IssueLibraryCardRequest request, CancellationToken cancellationToken)
    {
        var result = await _cardService.IssueCardAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetByBarcode), new { barcode = result.Value.Barcode }, result.Value);
        }

        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission(Permissions.LibraryCards.ManageStatus)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCardStatus([FromRoute] Guid id, [FromBody] UpdateLibraryCardStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _cardService.UpdateCardStatusAsync(id, request, cancellationToken);
        return HandleResult(result);
    }
}
