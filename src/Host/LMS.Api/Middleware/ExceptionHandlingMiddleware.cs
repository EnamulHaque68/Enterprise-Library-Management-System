using System.Text.Json;
using LMS.BuildingBlocks.Application.Exceptions;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Exceptions;
using LMS.BuildingBlocks.Observability.Correlation;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context, ICorrelationIdAccessor correlationIdAccessor, ITenantContext tenantContext)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred during request execution: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex, correlationIdAccessor, tenantContext);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        ICorrelationIdAccessor correlationIdAccessor,
        ITenantContext tenantContext)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, title, detail, errors) = exception switch
        {
            ApplicationValidationException valEx => (
                StatusCodes.Status400BadRequest,
                "Validation Error",
                "One or more validation errors occurred.",
                (object?)valEx.Errors.Select(e => new { property = e.PropertyName, error = e.ErrorMessage })
            ),
            DomainException domEx => (
                StatusCodes.Status422UnprocessableEntity,
                "Domain Rule Violation",
                domEx.Message,
                (object?)new { code = domEx.Code }
            ),
            ArgumentException argEx => (
                StatusCodes.Status400BadRequest,
                "Invalid Argument",
                argEx.Message,
                null
            ),
            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "Authentication is required to access this resource.",
                null
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                _environment.IsDevelopment()
                    ? $"{exception.Message} \n {exception.StackTrace}"
                    : "An unexpected internal server error occurred.",
                null
            )
        };

        context.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["correlationId"] = correlationIdAccessor.CorrelationId;
        if (tenantContext.IsResolved)
        {
            problemDetails.Extensions["tenantId"] = tenantContext.TenantId;
        }

        if (errors is not null)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        await context.Response.WriteAsync(json);
    }
}
