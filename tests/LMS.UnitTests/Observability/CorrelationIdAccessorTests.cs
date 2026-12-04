using FluentAssertions;
using LMS.BuildingBlocks.Observability.Correlation;
using Xunit;

namespace LMS.UnitTests.Observability;

public class CorrelationIdAccessorTests
{
    [Fact]
    public void CorrelationId_ShouldDefaultToNonEmptyValue()
    {
        var accessor = new CorrelationIdAccessor();
        accessor.CorrelationId.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void SetCorrelationId_ShouldUpdateValue()
    {
        var accessor = new CorrelationIdAccessor();
        const string customId = "CORR-12345-ABCDE";

        accessor.SetCorrelationId(customId);

        accessor.CorrelationId.Should().Be(customId);
    }
}
