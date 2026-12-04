using FluentAssertions;
using LMS.BuildingBlocks.Common.Results;
using Xunit;

namespace LMS.UnitTests.Common;

public class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessfulResult()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_ShouldCreateFailureResult()
    {
        var error = Error.NotFound("Entity.NotFound", "The requested entity was not found.");
        var result = Result.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public void Success_WithValue_ShouldContainValue()
    {
        const string expectedValue = "Hello World";
        var result = Result.Success(expectedValue);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(expectedValue);
    }

    [Fact]
    public void Failure_WithValue_ShouldThrowWhenAccessingValue()
    {
        var error = Error.Validation("Input.Invalid", "Invalid input value.");
        var result = Result.Failure<string>(error);

        result.IsFailure.Should().BeTrue();
        var act = () => _ = result.Value;
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Combine_ShouldReturnFirstFailure_WhenOneFails()
    {
        var r1 = Result.Success();
        var r2 = Result.Failure(Error.Conflict("Conflict.Item", "Item already exists."));
        var r3 = Result.Success();

        var combined = Result.Combine(r1, r2, r3);

        combined.IsFailure.Should().BeTrue();
        combined.Error.Code.Should().Be("Conflict.Item");
    }

    [Fact]
    public void Combine_ShouldReturnSuccess_WhenAllSucceed()
    {
        var r1 = Result.Success();
        var r2 = Result.Success();

        var combined = Result.Combine(r1, r2);

        combined.IsSuccess.Should().BeTrue();
    }
}
