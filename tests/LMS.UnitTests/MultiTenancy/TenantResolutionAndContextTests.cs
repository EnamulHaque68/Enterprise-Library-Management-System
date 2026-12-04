using System.Security.Claims;
using FluentAssertions;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.BuildingBlocks.MultiTenancy.Middleware;
using LMS.BuildingBlocks.MultiTenancy.Resolvers;
using LMS.BuildingBlocks.MultiTenancy.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.MultiTenancy;

public class TenantResolutionAndContextTests
{
    [Fact]
    public void TenantContext_SetTenant_SetsAllProperties()
    {
        var context = new TenantContext();
        var tenantId = Guid.NewGuid();
        var institutionId = Guid.NewGuid();

        context.SetTenant(tenantId, "STANFORD", "Stanford University", institutionId, "Active", "JwtClaim");

        context.IsResolved.Should().BeTrue();
        context.TenantId.Should().Be(tenantId);
        context.TenantCode.Should().Be("STANFORD");
        context.TenantName.Should().Be("Stanford University");
        context.InstitutionId.Should().Be(institutionId);
        context.TenantStatus.Should().Be("Active");
        context.ResolutionSource.Should().Be("JwtClaim");
        context.IsBypassEnabled.Should().BeFalse();
    }

    [Fact]
    public void TenantContext_Bypass_CanBeEnabledAndDisabled()
    {
        var context = new TenantContext();
        context.IsBypassEnabled.Should().BeFalse();

        context.EnableBypass();
        context.IsBypassEnabled.Should().BeTrue();

        context.DisableBypass();
        context.IsBypassEnabled.Should().BeFalse();
    }

    [Fact]
    public void TenantContext_Clear_ResetsAllProperties()
    {
        var context = new TenantContext();
        context.SetTenant(Guid.NewGuid(), "CODE", "Name");
        context.EnableBypass();

        context.Clear();

        context.IsResolved.Should().BeFalse();
        context.TenantId.Should().BeNull();
        context.TenantCode.Should().BeNull();
        context.TenantName.Should().BeNull();
        context.InstitutionId.Should().BeNull();
        context.IsBypassEnabled.Should().BeFalse();
        context.ResolutionSource.Should().BeNull();
    }

    [Fact]
    public async Task JwtClaimTenantResolver_ResolvesTenantId_FromClaims()
    {
        var resolver = new JwtClaimTenantResolver();
        var tenantId = Guid.NewGuid();

        var claims = new[]
        {
            new Claim("tenant_id", tenantId.ToString()),
            new Claim("tenant_code", "HARVARD"),
            new Claim("tenant_name", "Harvard Library")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantId.Should().Be(tenantId);
        result.TenantCode.Should().Be("HARVARD");
        result.TenantName.Should().Be("Harvard Library");
        result.Source.Should().Be("JwtClaim");
    }

    [Fact]
    public async Task JwtClaimTenantResolver_ReturnsNull_WhenUnauthenticated()
    {
        var resolver = new JwtClaimTenantResolver();
        var httpContext = new DefaultHttpContext();

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().BeNull();
    }

    [Fact]
    public async Task HeaderTenantResolver_ResolvesGuid_FromXTenantIdHeader()
    {
        var resolver = new HeaderTenantResolver();
        var tenantId = Guid.NewGuid();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Tenant-Id"] = tenantId.ToString();

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantId.Should().Be(tenantId);
        result.Source.Should().Be("HeaderId");
    }

    [Fact]
    public async Task HeaderTenantResolver_ResolvesCode_FromXTenantCodeHeader()
    {
        var resolver = new HeaderTenantResolver();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Tenant-Code"] = "oxford-univ";

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantCode.Should().Be("oxford-univ");
        result.Source.Should().Be("HeaderCode");
    }

    [Fact]
    public async Task HostTenantResolver_Resolves_CustomDomainHeader()
    {
        var resolver = new HostTenantResolver();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Tenant-Domain"] = "library.oxford.ac.uk";

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantCode.Should().Be("library.oxford.ac.uk");
        result.Source.Should().Be("HostDomainHeader");
    }

    [Fact]
    public async Task HostTenantResolver_Resolves_SubdomainFromHost()
    {
        var resolver = new HostTenantResolver();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Host = new HostString("cambridge.lms.domain.com");

        var result = await resolver.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantCode.Should().Be("cambridge");
        result.Source.Should().Be("Subdomain");
    }

    [Fact]
    public async Task HostTenantResolver_Ignores_LocalhostAndWwwAndApi()
    {
        var resolver = new HostTenantResolver();

        var ctxLocal = new DefaultHttpContext();
        ctxLocal.Request.Host = new HostString("localhost");
        (await resolver.ResolveTenantAsync(ctxLocal)).Should().BeNull();

        var ctxWww = new DefaultHttpContext();
        ctxWww.Request.Host = new HostString("www.lms.domain.com");
        (await resolver.ResolveTenantAsync(ctxWww)).Should().BeNull();

        var ctxApi = new DefaultHttpContext();
        ctxApi.Request.Host = new HostString("api.lms.domain.com");
        (await resolver.ResolveTenantAsync(ctxApi)).Should().BeNull();
    }

    [Fact]
    public async Task CompositeTenantResolver_PrioritizesResolversCorrectly()
    {
        var headerResolver = new HeaderTenantResolver();
        var hostResolver = new HostTenantResolver();
        var composite = new CompositeTenantResolver(
            new ITenantResolver[] { headerResolver, hostResolver }, 
            NullLogger<CompositeTenantResolver>.Instance);

        var httpContext = new DefaultHttpContext();
        var tenantId = Guid.NewGuid();
        httpContext.Request.Headers["X-Tenant-Id"] = tenantId.ToString();
        httpContext.Request.Host = new HostString("cambridge.lms.domain.com");

        var result = await composite.ResolveTenantAsync(httpContext);

        result.Should().NotBeNull();
        result!.TenantId.Should().Be(tenantId);
        result.Source.Should().Be("HeaderId");
    }

    [Fact]
    public async Task TenantResolutionMiddleware_BlocksSuspendedTenant_With403ProblemDetails()
    {
        var tenantId = Guid.NewGuid();
        var store = new InMemoryTestTenantStore();
        store.AddTenant(new TenantInfo(tenantId, "SUSPENDED_CORP", "Suspended Corp", "Suspended"));

        var headerResolver = new HeaderTenantResolver();
        var middleware = new TenantResolutionMiddleware(
            _ => Task.CompletedTask, 
            NullLogger<TenantResolutionMiddleware>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/catalog/books";
        httpContext.Request.Headers["X-Tenant-Id"] = tenantId.ToString();

        var tenantContext = new TenantContext();
        await middleware.InvokeAsync(httpContext, headerResolver, tenantContext, store);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        tenantContext.IsResolved.Should().BeFalse();
    }

    [Fact]
    public async Task TenantResolutionMiddleware_SetsResponseHeader_OnSuccessfulResolution()
    {
        var tenantId = Guid.NewGuid();
        var store = new InMemoryTestTenantStore();
        store.AddTenant(new TenantInfo(tenantId, "OXFORD", "Oxford Library", "Active"));

        var headerResolver = new HeaderTenantResolver();
        var nextInvoked = false;
        var middleware = new TenantResolutionMiddleware(
            _ => { nextInvoked = true; return Task.CompletedTask; }, 
            NullLogger<TenantResolutionMiddleware>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/catalog/books";
        httpContext.Request.Headers["X-Tenant-Id"] = tenantId.ToString();

        var tenantContext = new TenantContext();
        await middleware.InvokeAsync(httpContext, headerResolver, tenantContext, store);

        nextInvoked.Should().BeTrue();
        tenantContext.IsResolved.Should().BeTrue();
        tenantContext.TenantId.Should().Be(tenantId);
        httpContext.Response.Headers.ContainsKey("X-Tenant-Id").Should().BeTrue();
        httpContext.Response.Headers["X-Tenant-Id"].ToString().Should().Be(tenantId.ToString());
    }

    [Fact]
    public async Task TenantResolutionMiddleware_RejectsCrossTenantHeaderSpoofing_With403Forbidden()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var store = new InMemoryTestTenantStore();
        store.AddTenant(new TenantInfo(tenantA, "TENANT_A", "Tenant A", "Active"));
        store.AddTenant(new TenantInfo(tenantB, "TENANT_B", "Tenant B", "Active"));

        var composite = new CompositeTenantResolver(
            new ITenantResolver[] { new JwtClaimTenantResolver(), new HeaderTenantResolver() },
            NullLogger<CompositeTenantResolver>.Instance);

        var nextInvoked = false;
        var middleware = new TenantResolutionMiddleware(
            _ => { nextInvoked = true; return Task.CompletedTask; },
            NullLogger<TenantResolutionMiddleware>.Instance);

        var identity = new ClaimsIdentity(new[]
        {
            new Claim("tenant_id", tenantA.ToString()),
            new Claim(ClaimTypes.Role, "Librarian")
        }, "TestAuth");

        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
        httpContext.Request.Path = "/api/v1/books";
        httpContext.Request.Headers["X-Tenant-Id"] = tenantB.ToString();

        var tenantContext = new TenantContext();
        await middleware.InvokeAsync(httpContext, composite, tenantContext, store);

        nextInvoked.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        tenantContext.IsResolved.Should().BeFalse();
    }

    [Fact]
    public async Task TenantResolutionMiddleware_RejectsUnregisteredHeaderTenantId_With400BadRequest()
    {
        var unknownTenantId = Guid.NewGuid();
        var store = new InMemoryTestTenantStore();

        var headerResolver = new HeaderTenantResolver();
        var nextInvoked = false;
        var middleware = new TenantResolutionMiddleware(
            _ => { nextInvoked = true; return Task.CompletedTask; },
            NullLogger<TenantResolutionMiddleware>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/books";
        httpContext.Request.Headers["X-Tenant-Id"] = unknownTenantId.ToString();

        var tenantContext = new TenantContext();
        await middleware.InvokeAsync(httpContext, headerResolver, tenantContext, store);

        nextInvoked.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        tenantContext.IsResolved.Should().BeFalse();
    }

    private class InMemoryTestTenantStore : ITenantStore
    {
        private readonly List<TenantInfo> _tenants = new();

        public void AddTenant(TenantInfo info) => _tenants.Add(info);

        public Task<TenantInfo?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Id == tenantId));

        public Task<TenantInfo?> GetByCodeAsync(string tenantCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Code.Equals(tenantCode, StringComparison.OrdinalIgnoreCase)));

        public Task<TenantInfo?> GetByDomainAsync(string domain, CancellationToken cancellationToken = default) =>
            Task.FromResult(_tenants.FirstOrDefault(t => t.Code.Equals(domain, StringComparison.OrdinalIgnoreCase)));
    }
}
