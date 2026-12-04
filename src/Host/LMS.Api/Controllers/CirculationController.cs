using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class CirculationController : BaseApiController
{
    private readonly ICirculationService _circulationService;

    public CirculationController(ICirculationService circulationService)
    {
        _circulationService = circulationService;
    }

    [HttpPost("issue")]
    [HasPermission(Permissions.Circulation.Issue)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> IssueBook([FromBody] IssueBookRequest request, CancellationToken cancellationToken)
    {
        var result = await _circulationService.IssueBookAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("return")]
    [HasPermission(Permissions.Circulation.Return)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReturnBook([FromBody] ReturnBookRequest request, CancellationToken cancellationToken)
    {
        var result = await _circulationService.ReturnBookAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("renew")]
    [HasPermission(Permissions.Circulation.Renew)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RenewLoan([FromBody] RenewLoanRequest request, CancellationToken cancellationToken)
    {
        var result = await _circulationService.RenewLoanAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("loans")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLoans([FromQuery] LoanFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _circulationService.GetPagedLoansAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("loans/{id:guid}")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLoanById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _circulationService.GetLoanByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("loans/active")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveLoans([FromQuery] LoanFilterRequest request, CancellationToken cancellationToken)
    {
        request.Status = "Active";
        var result = await _circulationService.GetPagedLoansAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("loans/overdue")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverdueLoans([FromQuery] LoanFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _circulationService.GetOverdueLoansAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("loans/member/{memberId:guid}")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLoansByMember([FromRoute] Guid memberId, CancellationToken cancellationToken)
    {
        var result = await _circulationService.GetActiveLoansByMemberAsync(memberId, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("stats")]
    [HasPermission(Permissions.Circulation.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCirculationStats([FromQuery] Guid? branchId, CancellationToken cancellationToken)
    {
        var result = await _circulationService.GetCirculationStatsAsync(branchId, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("process-overdue")]
    [HasPermission(Permissions.Circulation.Manage)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ProcessOverdueLoans(CancellationToken cancellationToken)
    {
        var result = await _circulationService.ProcessOverdueLoansAsync(cancellationToken);
        return HandleResult(result);
    }
}
