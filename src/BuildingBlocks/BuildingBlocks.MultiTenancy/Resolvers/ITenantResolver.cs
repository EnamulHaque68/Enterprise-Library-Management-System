using Microsoft.AspNetCore.Http;

namespace LMS.BuildingBlocks.MultiTenancy.Resolvers;

public interface ITenantResolver
{
    Task<TenantResolutionResult?> ResolveTenantAsync(HttpContext httpContext);
}

public sealed record TenantResolutionResult(
    Guid TenantId, 
    string? TenantCode = null, 
    string? TenantName = null, 
    Guid? InstitutionId = null,
    string? Status = "Active",
    string? Source = null);
