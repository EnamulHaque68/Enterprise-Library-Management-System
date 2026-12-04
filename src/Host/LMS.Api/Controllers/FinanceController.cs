using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Authorization.Constants;
using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Contracts.Finance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/v1/finance")]
[Authorize]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public FinanceController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpPost("fines")]
    [HasPermission(Permissions.Finance.Assess)]
    public async Task<IActionResult> AssessFine([FromBody] AssessFineRequest request, CancellationToken ct)
    {
        var result = await _financeService.AssessFineAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return CreatedAtAction(nameof(GetFineById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPost("fines/{id:guid}/waive")]
    [HasPermission(Permissions.Finance.Waive)]
    public async Task<IActionResult> WaiveFine([FromRoute] Guid id, [FromBody] WaiveFineRequest request, CancellationToken ct)
    {
        var result = await _financeService.WaiveFineAsync(id, request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            if (result.Error.Code.Contains("Conflict", StringComparison.OrdinalIgnoreCase) || result.Error.Code.Contains("Already", StringComparison.OrdinalIgnoreCase))
                return Conflict(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return Ok(result.Value);
    }

    [HttpGet("fines/{id:guid}")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetFineById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _financeService.GetFineByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("fines")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetPagedFines([FromQuery] FineFilterRequest request, CancellationToken ct)
    {
        var result = await _financeService.GetPagedFinesAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("fines/member/{memberId:guid}/outstanding")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetOutstandingFinesByMember([FromRoute] Guid memberId, CancellationToken ct)
    {
        var result = await _financeService.GetOutstandingFinesByMemberAsync(memberId, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("fines/member/{memberId:guid}/summary")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetMemberFinancialSummary([FromRoute] Guid memberId, CancellationToken ct)
    {
        var result = await _financeService.GetMemberFinancialSummaryAsync(memberId, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("calculate-overdue/{loanId:guid}")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> CalculateOverdueFine([FromRoute] Guid loanId, [FromQuery] DateTime? returnDateUtc, CancellationToken ct)
    {
        var result = await _financeService.CalculateOverdueFineAsync(loanId, returnDateUtc, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpPost("payments")]
    [HasPermission(Permissions.Finance.Collect)]
    public async Task<IActionResult> RecordPayment([FromBody] RecordPaymentRequest request, CancellationToken ct)
    {
        var result = await _financeService.RecordPaymentAsync(request, ct);
        if (result.IsFailure)
        {
            if (result.Error.Code.Contains("NotFound", StringComparison.OrdinalIgnoreCase))
                return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });
        }

        return CreatedAtAction(nameof(GetPaymentById), new { id = result.Value.Id }, result.Value);
    }

    [HttpGet("payments/{id:guid}")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetPaymentById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _financeService.GetPaymentByIdAsync(id, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("payments")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetPagedPayments([FromQuery] PaymentFilterRequest request, CancellationToken ct)
    {
        var result = await _financeService.GetPagedPaymentsAsync(request, ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("receipts/{paymentId:guid}")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetReceiptByPaymentId([FromRoute] Guid paymentId, CancellationToken ct)
    {
        var result = await _financeService.GetReceiptByPaymentIdAsync(paymentId, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("receipts/number/{receiptNumber}")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetReceiptByNumber([FromRoute] string receiptNumber, CancellationToken ct)
    {
        var result = await _financeService.GetReceiptByNumberAsync(receiptNumber, ct);
        if (result.IsFailure)
            return NotFound(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }

    [HttpGet("stats")]
    [HasPermission(Permissions.Finance.View)]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var result = await _financeService.GetStatsAsync(ct);
        if (result.IsFailure)
            return BadRequest(new ProblemDetails { Title = result.Error.Code, Detail = result.Error.Description });

        return Ok(result.Value);
    }
}
