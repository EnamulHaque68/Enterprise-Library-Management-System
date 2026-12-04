using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/book-copies")]
[Route("api/v1/bookcopies")]
public class BookCopiesController : BaseApiController
{
    private readonly IBookCopyService _copyService;

    public BookCopiesController(IBookCopyService copyService)
    {
        _copyService = copyService;
    }

    [HttpGet]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBookCopies([FromQuery] BookCopyFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetPagedAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-barcode/{barcode}")]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByBarcode([FromRoute] string barcode, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetByBarcodeAsync(barcode, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-accession/{accessionNumber}")]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByAccessionNumber([FromRoute] string accessionNumber, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetByAccessionNumberAsync(accessionNumber, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("book/{bookId:guid}")]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCopiesByBookId([FromRoute] Guid bookId, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetCopiesByBookIdAsync(bookId, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Copies.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateBookCopy([FromBody] CreateBookCopyRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Copies.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBookCopy([FromRoute] Guid id, [FromBody] UpdateBookCopyRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.UpdateAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission(Permissions.Copies.UpdateStatus)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] UpdateCopyStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.UpdateStatusAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/condition")]
    [HasPermission(Permissions.Copies.UpdateCondition)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCondition([FromRoute] Guid id, [FromBody] UpdateCopyConditionRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.UpdateConditionAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/move")]
    [HasPermission(Permissions.Copies.Move)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MoveCopy([FromRoute] Guid id, [FromBody] MoveCopyRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.MoveCopyAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/withdraw")]
    [HasPermission(Permissions.Copies.Withdraw)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> WithdrawCopy([FromRoute] Guid id, [FromBody] WithdrawCopyRequest request, CancellationToken cancellationToken)
    {
        var result = await _copyService.WithdrawCopyAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/history")]
    [HasPermission(Permissions.Copies.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatusHistory([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetStatusHistoryAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/transactions")]
    [HasPermission(Permissions.Inventory.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _copyService.GetTransactionsAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Copies.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBookCopy([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _copyService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
