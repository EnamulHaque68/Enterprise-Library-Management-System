using FluentAssertions;
using LMS.BuildingBlocks.Common.Guards;
using Xunit;

namespace LMS.UnitTests.Common;

public class GuardTests
{
    [Fact]
    public void AgainstNull_ShouldThrow_WhenInputIsNull()
    {
        string? input = null;
        var act = () => Guard.AgainstNull(input, nameof(input));
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AgainstNull_ShouldReturnInput_WhenNotNull()
    {
        var input = "valid";
        var result = Guard.AgainstNull(input, nameof(input));
        result.Should().Be(input);
    }

    [Fact]
    public void AgainstNullOrWhiteSpace_ShouldThrow_WhenEmptyOrWhitespace()
    {
        var actEmpty = () => Guard.AgainstNullOrWhiteSpace("", "param");
        var actWhitespace = () => Guard.AgainstNullOrWhiteSpace("   ", "param");

        actEmpty.Should().Throw<ArgumentException>();
        actWhitespace.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AgainstNegativeOrZero_ShouldThrow_WhenZeroOrNegative()
    {
        var actZero = () => Guard.AgainstNegativeOrZero(0, "param");
        var actNegative = () => Guard.AgainstNegativeOrZero(-5, "param");

        actZero.Should().Throw<ArgumentOutOfRangeException>();
        actNegative.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AgainstDefault_ShouldThrow_WhenGuidIsEmpty()
    {
        var act = () => Guard.AgainstDefault(Guid.Empty, "tenantId");
        act.Should().Throw<ArgumentException>();
    }
}
