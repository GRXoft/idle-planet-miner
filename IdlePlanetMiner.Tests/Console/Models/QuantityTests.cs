using System.Numerics;
using FluentAssertions;
using IdlePlanetMiner.Console.Models;

namespace IdlePlanetMiner.Tests.Console.Models;

[TestFixture]
public class QuantityTests
{
    [TestCase("0")]
    [TestCase("123")]
    [TestCase("999999")]
    [TestCase("9223372036854775807")]
    public void TryParse_ReturnsParsedValue_WhenInputIsAnIntegerString(string input)
    {
        // Arrange
        var expected = BigInteger.Parse(input);

        // Act
        var success = Quantity.TryParse(input, out var quantity);

        // Assert
        success.Should().BeTrue();
        quantity.Value.Should().Be(expected);
    }

    [TestCase("K", 1)]
    [TestCase("M", 2)]
    [TestCase("B", 3)]
    [TestCase("T", 4)]
    [TestCase("q", 5)]
    [TestCase("Q", 6)]
    [TestCase("s", 7)]
    [TestCase("S", 8)]
    [TestCase("O", 9)]
    [TestCase("N", 10)]
    [TestCase("D", 11)]
    public void TryParse_ReturnsParsedValue_WhenInputIsDecimalWithSuffix(string suffix, int exponent)
    {
        // Arrange
        var input = "12.34" + suffix;
        var expected = new BigInteger(1234) * BigInteger.Pow(1000, exponent) / 100;

        // Act
        var success = Quantity.TryParse(input, out var quantity);

        // Assert
        success.Should().BeTrue();
        quantity.Value.Should().Be(expected);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("   ")]
    [TestCase("\t")]
    [TestCase("\r\n")]
    public void TryParse_ReturnsFalse_WhenInputIsNullEmptyOrWhitespace(string? input)
    {
        // Act
        var success = Quantity.TryParse(input, out var quantity);

        // Assert
        success.Should().BeFalse();
        quantity.Should().Be(default(Quantity));
    }

    [TestCase("12.34")]
    [TestCase(".34")]
    [TestCase("12.")]
    public void TryParse_ReturnsFalse_WhenDecimalHasNoSuffix(string input)
    {
        // Act
        var success = Quantity.TryParse(input, out var quantity);

        // Assert
        success.Should().BeFalse();
        quantity.Should().Be(default(Quantity));
    }

    [TestCase("123X")]
    [TestCase("12.34X")]
    [TestCase("12.34KK")]
    [TestCase("12.34u")]
    public void TryParse_ReturnsFalse_WhenSuffixIsUnknown(string input)
    {
        // Act
        var success = Quantity.TryParse(input, out var quantity);

        // Assert
        success.Should().BeFalse();
        quantity.Should().Be(default(Quantity));
    }
}
