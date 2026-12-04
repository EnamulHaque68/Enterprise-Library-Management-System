using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class EventsController : BaseApiController
{
    private readonly ILibraryEventService _eventService;
    private readonly ICurrentUser _currentUser;

    public EventsController(
        ILibraryEventService eventService,
        ICurrentUser currentUser)
    {
        _eventService = eventService;
        _currentUser = currentUser;
    }

    [HttpGet]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEvents([FromQuery] LibraryEventFilterRequest request, CancellationToken ct)
    {
        var result = await _eventService.GetEventsAsync(request, ct);
        return HandleResult(result);
    }

    [HttpGet("stats")]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var result = await _eventService.GetEventsDashboardStatsAsync(ct);
        return HandleResult(result);
    }

    [HttpGet("public")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublicUpcomingEvents([FromQuery] int count = 10, CancellationToken ct = default)
    {
        var result = await _eventService.GetPublicUpcomingEventsAsync(count, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEventById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _eventService.GetEventByIdAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Events.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEvent([FromBody] CreateLibraryEventRequest request, CancellationToken ct)
    {
        var result = await _eventService.CreateEventAsync(request, ct);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetEventById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Events.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEvent([FromRoute] Guid id, [FromBody] UpdateLibraryEventRequest request, CancellationToken ct)
    {
        var result = await _eventService.UpdateEventAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Events.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEvent([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _eventService.DeleteEventAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/publish")]
    [HasPermission(Permissions.Events.Publish)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PublishEvent([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _eventService.PublishEventAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [HasPermission(Permissions.Events.Publish)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelEvent([FromRoute] Guid id, [FromBody] CancelEventRegistrationRequest? request, CancellationToken ct)
    {
        var result = await _eventService.CancelEventAsync(id, request?.CancellationReason, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/complete")]
    [HasPermission(Permissions.Events.Publish)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteEvent([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _eventService.CompleteEventAsync(id, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/register")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterForEvent([FromRoute] Guid id, [FromBody] RegisterForEventRequest request, CancellationToken ct)
    {
        request.LibraryEventId = id;
        var result = await _eventService.RegisterForEventAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpPost("registrations/{registrationId:guid}/cancel")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelRegistration([FromRoute] Guid registrationId, [FromBody] CancelEventRegistrationRequest request, CancellationToken ct)
    {
        var result = await _eventService.CancelRegistrationAsync(registrationId, request, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/registrations")]
    [HasPermission(Permissions.Events.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEventRegistrations([FromRoute] Guid id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var result = await _eventService.GetEventRegistrationsAsync(id, pageNumber, pageSize, ct);
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/attendance")]
    [HasPermission(Permissions.Events.ManageAttendance)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarkAttendance([FromRoute] Guid id, [FromBody] MarkAttendanceRequest request, CancellationToken ct)
    {
        var result = await _eventService.MarkAttendanceAsync(id, request, ct);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}/attendance")]
    [HasPermission(Permissions.Events.ManageAttendance)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEventAttendance([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _eventService.GetEventAttendanceAsync(id, ct);
        return HandleResult(result);
    }

    [HttpGet("my-registrations")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyRegistrations(CancellationToken ct)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _eventService.GetMyRegistrationsAsync(ct);
        return HandleResult(result);
    }
}
