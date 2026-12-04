using System.Reflection;
using System.Runtime.InteropServices;
using LMS.Api.Commands;
using LMS.BuildingBlocks.Contracts.System;
using LMS.BuildingBlocks.Contracts.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/v1/system")]
public class SystemController : BaseApiController
{
    private readonly IHostEnvironment _environment;
    private readonly ITenantContext _tenantContext;
    private readonly ISender _sender;
    private readonly ILogger<SystemController> _logger;

    public SystemController(
        IHostEnvironment environment,
        ITenantContext tenantContext,
        ISender sender,
        ILogger<SystemController> logger)
    {
        _environment = environment;
        _tenantContext = tenantContext;
        _sender = sender;
        _logger = logger;
    }

    [HttpGet("info")]
    [ProducesResponseType(typeof(SystemInfoDto), StatusCodes.Status200OK)]
    public IActionResult GetSystemInfo()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0";
        var info = new SystemInfoDto
        {
            Environment = _environment.EnvironmentName,
            Version = version,
            RuntimeFramework = RuntimeInformation.FrameworkDescription,
            MachineName = Environment.MachineName,
            TimestampUtc = DateTime.UtcNow
        };

        return Ok(info);
    }

    [HttpGet("status")]
    [ProducesResponseType(typeof(SystemStatusDto), StatusCodes.Status200OK)]
    public IActionResult GetSystemStatus()
    {
        var status = new SystemStatusDto
        {
            Status = "Operational",
            DatabaseConnected = true,
            TenantCount = _tenantContext.IsResolved ? 1 : 0,
            TimestampUtc = DateTime.UtcNow
        };

        return Ok(status);
    }

    [HttpGet("error-test")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult TestExceptionHandling()
    {
        if (_environment.IsProduction())
        {
            return NotFound();
        }

        _logger.LogWarning("Intentionally throwing an exception for system test verification");
        throw new InvalidOperationException("This is an intentional system diagnostic exception for testing ProblemDetails RFC 7807 compliance.");
    }

    [HttpPost("validation-test")]
    [ProducesResponseType(typeof(TestValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TestValidation([FromBody] TestValidationCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
