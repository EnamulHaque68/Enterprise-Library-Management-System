using FluentAssertions;
using LMS.BuildingBlocks.MultiTenancy.Context;
using Xunit;

namespace LMS.UnitTests.MultiTenancy;

public class TenantContextTests
{
    [Fact]
    public void SetTenant_ShouldUpdateContext_AndSetIsResolvedTrue()
    {
        var context = new TenantContext();
        var tenantId = Guid.NewGuid();

        context.IsResolved.Should().BeFalse();

        context.SetTenant(tenantId, "TENANT_01", "Acme University");

        context.IsResolved.Should().BeTrue();
        context.TenantId.Should().Be(tenantId);
        context.TenantCode.Should().Be("TENANT_01");
        context.TenantName.Should().Be("Acme University");
    }

    [Fact]
    public void Clear_ShouldResetContext()
    {
        var context = new TenantContext();
        context.SetTenant(Guid.NewGuid(), "CODE", "Name");

        context.Clear();

        context.IsResolved.Should().BeFalse();
        context.TenantId.Should().BeNull();
        context.TenantCode.Should().BeNull();
    }
}
