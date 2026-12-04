using LMS.BuildingBlocks.Authorization.Attributes;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[Authorize]
public class PublishersController : BaseApiController
{
    private readonly IPublisherService _publisherService;

    public PublishersController(IPublisherService publisherService)
    {
        _publisherService = publisherService;
    }

    [HttpGet]
    [HasPermission(Permissions.Publishers.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublishers([FromQuery] PublisherFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _publisherService.GetPublishersAsync(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permissions.Publishers.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPublisherById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _publisherService.GetPublisherByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Publishers.Create)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePublisher([FromBody] CreatePublisherRequest request, CancellationToken cancellationToken)
    {
        var result = await _publisherService.CreatePublisherAsync(request, cancellationToken);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetPublisherById), new { id = result.Value.Id }, result.Value);
        }
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Publishers.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePublisher([FromRoute] Guid id, [FromBody] UpdatePublisherRequest request, CancellationToken cancellationToken)
    {
        var result = await _publisherService.UpdatePublisherAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Publishers.Delete)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeletePublisher([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _publisherService.DeletePublisherAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
