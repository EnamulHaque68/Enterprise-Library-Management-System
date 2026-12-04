using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[Route("api/v1/reading-programs")]
[Route("api/v1/readingprograms")]
public class ReadingProgramsController : BaseApiController
{
    private readonly IReadingProgramService _programService;
    private readonly ICurrentUser _currentUser;

    public ReadingProgramsController(
        IReadingProgramService programService,
        ICurrentUser currentUser)
    {
        _programService = programService;
        _currentUser = currentUser;
    }

    [HttpGet]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReadingPrograms([FromQuery] ReadingProgramFilterRequest request, CancellationToken ct)
    {
        var result = await _programService.GetReadingProgramsAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReadingProgramById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _programService.GetReadingProgramByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Events.ManagePrograms)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateReadingProgram([FromBody] CreateReadingProgramRequest request, CancellationToken ct)
    {
        var result = await _programService.CreateReadingProgramAsync(request, ct);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetReadingProgramById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Events.ManagePrograms)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateReadingProgram([FromRoute] Guid id, [FromBody] UpdateReadingProgramRequest request, CancellationToken ct)
    {
        var result = await _programService.UpdateReadingProgramAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Events.ManagePrograms)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReadingProgram([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _programService.DeleteReadingProgramAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/activate")]
    [HasPermission(Permissions.Events.ManagePrograms)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateReadingProgram([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _programService.ActivateReadingProgramAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/close")]
    [HasPermission(Permissions.Events.ManagePrograms)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CloseReadingProgram([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _programService.CloseReadingProgramAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/enroll")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Enroll([FromRoute] Guid id, [FromBody] EnrollInReadingProgramRequest request, CancellationToken ct)
    {
        request.ReadingProgramId = id;
        var result = await _programService.EnrollMemberAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpPost("progress")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> LogProgress([FromBody] LogReadingProgressRequest request, CancellationToken ct)
    {
        var result = await _programService.LogProgressAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("my-enrollments")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyEnrollments(CancellationToken ct)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _programService.GetMyEnrollmentsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/enrollments")]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProgramEnrollments([FromRoute] Guid id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var result = await _programService.GetProgramEnrollmentsAsync(id, pageNumber, pageSize, ct);
        return HandleResult(result);
    }
}
