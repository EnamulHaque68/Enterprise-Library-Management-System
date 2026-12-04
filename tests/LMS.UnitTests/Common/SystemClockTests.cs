using FluentAssertions;
using LMS.BuildingBlocks.Common.Timing;
using Xunit;

namespace LMS.UnitTests.Common;

public class SystemClockTests
{
    [Fact]
    public void UtcNow_ShouldReturnCurrentUtcTime()
    {
        var clock = new SystemClock();
        var before = DateTime.UtcNow.AddSeconds(-1);
        var now = clock.UtcNow;
        var after = DateTime.UtcNow.AddSeconds(1);

        now.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }
}
