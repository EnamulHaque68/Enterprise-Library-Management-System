using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Authorization.Constants;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/notifications")]
public class NotificationsController : BaseApiController
{
    private readonly INotificationService _notificationService;
    private readonly ICurrentUser _currentUser;

    public NotificationsController(INotificationService notificationService, ICurrentUser currentUser)
    {
        _notificationService = notificationService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] NotificationFilterRequest request, CancellationToken cancellationToken)
    {
        // If caller is not staff with Manage permission, force filter to their own notifications
        var isStaff = _currentUser.Role is "SuperAdmin" or "InstitutionAdmin" or "Librarian" 
            || _currentUser.Permissions.Contains(Permissions.Notifications.Manage);
        if (!isStaff)
        {
            if (_currentUser.UserId.HasValue)
            {
                request.UserId = _currentUser.UserId.Value;
            }
        }

        var result = await _notificationService.GetNotificationsAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _notificationService.GetNotificationByIdAsync(id, cancellationToken);
        if (item == null) return NotFound();

        // Enforce user isolation if patron
        var isStaff = _currentUser.Role is "SuperAdmin" or "InstitutionAdmin" or "Librarian" 
            || _currentUser.Permissions.Contains(Permissions.Notifications.Manage);
        if (!isStaff)
        {
            if (item.UserId.HasValue && item.UserId != _currentUser.UserId)
            {
                return Forbid();
            }
        }

        return Ok(item);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue) return Ok(new NotificationUnreadCountDto { UnreadCount = 0 });

        var count = await _notificationService.GetUnreadCountAsync(_currentUser.UserId.Value, cancellationToken);
        return Ok(new NotificationUnreadCountDto { UnreadCount = count });
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _notificationService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }

    [HttpPost]
    [HasPermission(Permissions.Notifications.Manage)]
    public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationRequest request, CancellationToken cancellationToken)
    {
        var notification = await _notificationService.CreateNotificationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = notification.Id }, notification);
    }

    [HttpPost("dispatch")]
    [HasPermission(Permissions.Notifications.Manage)]
    public async Task<IActionResult> DispatchNotification([FromBody] DispatchNotificationRequest request, CancellationToken cancellationToken)
    {
        var notification = await _notificationService.DispatchTemplateNotificationAsync(request, cancellationToken);
        return Ok(notification);
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        var success = await _notificationService.MarkAsReadAsync(id, cancellationToken);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue) return Ok(new { count = 0 });

        var count = await _notificationService.MarkAllAsReadAsync(_currentUser.UserId.Value, cancellationToken);
        return Ok(new { count });
    }

    [HttpPost("{id:guid}/retry")]
    [HasPermission(Permissions.Notifications.Retry)]
    public async Task<IActionResult> RetryNotification(Guid id, CancellationToken cancellationToken)
    {
        var success = await _notificationService.RetryNotificationAsync(id, cancellationToken);
        if (!success) return BadRequest(new { message = "Failed to retry notification delivery." });
        return Ok(new { success = true });
    }

    // Preferences Endpoints
    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreferences(CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue) return BadRequest("Authenticated user ID required.");

        var prefs = await _notificationService.GetUserPreferencesAsync(_currentUser.UserId.Value, cancellationToken);
        return Ok(prefs);
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] BatchUpdatePreferencesRequest request, CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue) return BadRequest("Authenticated user ID required.");

        await _notificationService.UpdateUserPreferencesAsync(_currentUser.UserId.Value, request, cancellationToken);
        return Ok(new { success = true });
    }

    // Template Endpoints
    [HttpGet("templates")]
    [HasPermission(Permissions.Notifications.Templates)]
    public async Task<IActionResult> GetTemplates(CancellationToken cancellationToken)
    {
        var list = await _notificationService.GetTemplatesAsync(cancellationToken);
        return Ok(list);
    }

    [HttpGet("templates/{code}")]
    [HasPermission(Permissions.Notifications.Templates)]
    public async Task<IActionResult> GetTemplateByCode(string code, CancellationToken cancellationToken)
    {
        var template = await _notificationService.GetTemplateByCodeAsync(code, cancellationToken);
        if (template == null) return NotFound();
        return Ok(template);
    }

    [HttpPost("templates")]
    [HasPermission(Permissions.Notifications.Templates)]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateNotificationTemplateRequest request, CancellationToken cancellationToken)
    {
        var created = await _notificationService.CreateTemplateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTemplateByCode), new { code = created.TemplateCode }, created);
    }

    [HttpPut("templates/{id:guid}")]
    [HasPermission(Permissions.Notifications.Templates)]
    public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] UpdateNotificationTemplateRequest request, CancellationToken cancellationToken)
    {
        var updated = await _notificationService.UpdateTemplateAsync(id, request, cancellationToken);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("templates/{id:guid}")]
    [HasPermission(Permissions.Notifications.Templates)]
    public async Task<IActionResult> DeleteTemplate(Guid id, CancellationToken cancellationToken)
    {
        var success = await _notificationService.DeleteTemplateAsync(id, cancellationToken);
        if (!success) return NotFound();
        return NoContent();
    }
}
