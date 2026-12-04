using System.Security.Claims;
using FluentAssertions;
using LMS.BuildingBlocks.Authorization.Handlers;
using LMS.BuildingBlocks.Authorization.Providers;
using LMS.BuildingBlocks.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.UnitTests.Identity;

public class PermissionEvaluationTests
{
    private readonly PermissionAuthorizationHandler _handler = new();

    [Fact]
    public async Task HandleAsync_ShouldSucceed_WhenUserHasMatchingPermissionClaim()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim("permission", "Users.View"),
            new Claim("permission", "Catalog.View")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var requirement = new PermissionRequirement("Users.View");
        var context = new AuthorizationHandlerContext(new[] { requirement }, principal, null);

        await _handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ShouldSucceed_WithCaseInsensitivePermissionComparison()
    {
        var claims = new[]
        {
            new Claim("permission", "users.view")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var requirement = new PermissionRequirement("USERS.VIEW");
        var context = new AuthorizationHandlerContext(new[] { requirement }, principal, null);

        await _handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ShouldNotSucceed_WhenUserLacksRequiredPermission()
    {
        var claims = new[]
        {
            new Claim("permission", "Catalog.View")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var requirement = new PermissionRequirement("Users.Delete");
        var context = new AuthorizationHandlerContext(new[] { requirement }, principal, null);

        await _handler.HandleAsync(context);

        context.HasSucceeded.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_ShouldNotSucceed_WhenUserIsUnauthenticated()
    {
        var identity = new ClaimsIdentity(); // Unauthenticated
        var principal = new ClaimsPrincipal(identity);

        var requirement = new PermissionRequirement("Users.View");
        var context = new AuthorizationHandlerContext(new[] { requirement }, principal, null);

        await _handler.HandleAsync(context);

        context.HasSucceeded.Should().BeFalse();
    }

    [Fact]
    public async Task PermissionPolicyProvider_ShouldDynamicallyBuildPolicyWithRequirement()
    {
        var options = Options.Create(new AuthorizationOptions());
        var provider = new PermissionPolicyProvider(options);

        var policy = await provider.GetPolicyAsync("Users.ManageStatus");

        policy.Should().NotBeNull();
        policy!.Requirements.OfType<PermissionRequirement>()
            .Should().ContainSingle(pr => pr.Permission == "Users.ManageStatus");
    }
}
