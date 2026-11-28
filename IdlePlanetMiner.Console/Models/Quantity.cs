using System.Numerics;

namespace IdlePlanetMiner.Console.Models;

public readonly record struct Quantity(BigInteger Value)
{
    private const short SuffixMultiplierBase = 1000;

    /// <summary>
    /// Defines the ordered suffixes used to format quantities.
    /// Each suffix represents a power of 1000, starting from the empty string for 10^0, "K" for 10^3, "M" for 10^6, and so on (the power of 1000 is determined by the index of the suffix in the list).
    /// </summary>
    private static readonly IReadOnlyList<string> _suffixes = ["", "K", "M", "B", "T", "q", "Q", "s", "S", "O", "N", "D"];

    public static bool TryParse(string? s, out Quantity quantity)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            quantity = default;
            return false;
        }

        var input = s.AsSpan().Trim();

        if (char.IsDigit(input[^1]))
            return TryParseSimple(input, out quantity);

        return TryParseComplex(input, out quantity);
    }

    private static bool TryParseSimple(ReadOnlySpan<char> input, out Quantity quantity)
    {
        if (!BigInteger.TryParse(input, out var value))
        {
            quantity = default;
            return false;
        }

        quantity = new Quantity(value);
        return true;
    }

    private static bool TryParseComplex(ReadOnlySpan<char> input, out Quantity quantity)
    {
        for (var index = 1; index < _suffixes.Count; index++)
        {
            var suffix = _suffixes[index];

            if (!input.EndsWith(suffix, StringComparison.Ordinal))
                continue;

            var numberPart = input[..^suffix.Length];

            if (!decimal.TryParse(numberPart, out var decimalValue))
            {
                quantity = default;
                return false;
            }

            var integerValue = (BigInteger)(decimalValue * 100);
            var multiplier = BigInteger.Pow(SuffixMultiplierBase, index) / 100;

            quantity = new Quantity(integerValue * multiplier);
            return true;
        }

        quantity = default;
        return false;
    }
}
