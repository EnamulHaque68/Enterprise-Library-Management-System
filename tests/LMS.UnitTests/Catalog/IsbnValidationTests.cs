using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Catalog;
using Xunit;

namespace LMS.UnitTests.Catalog;

public class IsbnValidationTests
{
    private readonly IIsbnValidator _validator = new IsbnValidator();

    [Theory]
    [InlineData("0-306-40615-2")]
    [InlineData("0471958697")]
    [InlineData("0-8044-2957-X")]
    [InlineData("080442957x")] // lowercase x
    public void IsValidIsbn10_WithValidInputs_ReturnsTrue(string isbn)
    {
        var result = _validator.Validate(isbn);

        result.IsValid.Should().BeTrue();
        result.IsbnType.Should().Be("ISBN-10");
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("0-306-40615-3")] // wrong check digit
    [InlineData("080442957Y")] // non-X letter
    [InlineData("123456789")]  // 9 digits
    [InlineData("12345678901")] // 11 digits
    public void IsValidIsbn10_WithInvalidInputs_ReturnsFalse(string isbn)
    {
        var result = _validator.Validate(isbn);

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("978-0-306-40615-7")]
    [InlineData("9780134685991")]
    [InlineData("978-3-16-148410-0")]
    [InlineData("979-1-09-063607-1")]
    public void IsValidIsbn13_WithValidInputs_ReturnsTrue(string isbn)
    {
        var result = _validator.Validate(isbn);

        result.IsValid.Should().BeTrue();
        result.IsbnType.Should().Be("ISBN-13");
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("978-0-306-40615-8")] // wrong check digit
    [InlineData("977-0-306-40615-7")] // wrong prefix (977)
    [InlineData("978013468599X")] // letter in ISBN-13
    public void IsValidIsbn13_WithInvalidInputs_ReturnsFalse(string isbn)
    {
        var result = _validator.Validate(isbn);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithNullOrEmpty_ReturnsValid()
    {
        var resultNull = _validator.Validate(null);
        var resultEmpty = _validator.Validate("   ");

        resultNull.IsValid.Should().BeTrue();
        resultEmpty.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Format_FormatsIsbnCorrectly()
    {
        var formatted13 = _validator.Format("9780134685991");
        formatted13.Should().Contain("-");

        var formatted10 = _validator.Format("0471958697");
        formatted10.Should().Contain("-");
    }
}
