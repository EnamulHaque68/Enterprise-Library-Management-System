using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities;
using Xunit;

namespace LMS.UnitTests.Domain;

public class SampleEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public SampleEntity(Guid id) : base(id) { }
    public SampleEntity() : base() { }
}

public class SampleTenantEntity : BaseTenantEntity
{
    public SampleTenantEntity(Guid tenantId) : base(tenantId) { }
}

public class EntityTests
{
    [Fact]
    public void Entities_WithSameId_ShouldBeEqual()
    {
        var id = Guid.NewGuid();
        var entity1 = new SampleEntity(id) { Name = "First" };
        var entity2 = new SampleEntity(id) { Name = "Second" };

        (entity1 == entity2).Should().BeTrue();
        entity1.Equals(entity2).Should().BeTrue();
    }

    [Fact]
    public void Entities_WithDifferentIds_ShouldNotBeEqual()
    {
        var entity1 = new SampleEntity(Guid.NewGuid());
        var entity2 = new SampleEntity(Guid.NewGuid());

        (entity1 == entity2).Should().BeFalse();
        entity1.Equals(entity2).Should().BeFalse();
    }

    [Fact]
    public void BaseEntity_ShouldHaveAuditPropertiesInitialized()
    {
        var entity = new SampleEntity();

        entity.Id.Should().NotBeEmpty();
        entity.CreatedAtUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        entity.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void BaseTenantEntity_ShouldAssignTenantId()
    {
        var tenantId = Guid.NewGuid();
        var entity = new SampleTenantEntity(tenantId);

        entity.TenantId.Should().Be(tenantId);
    }
}
