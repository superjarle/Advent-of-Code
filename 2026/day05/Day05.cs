using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

internal static class Day05
{
    public static object Part1(string input) => SumReachableValues(input, maxPresses: 3);

    public static object Part2(string input) => SumReachableValues(input, maxValue: 9999);

    private static BigInteger SumReachableValues(string input, int? maxPresses = null, int? maxValue = null)
    {
        var buttons = Regex.Matches(input, @"\[([^\[\]]+)\]")
            .Select(match => ParseButton(match.Groups[1].Value))
            .ToArray();
        var reached = new HashSet<BigInteger> { BigInteger.Zero };
        var frontier = new List<BigInteger> { BigInteger.Zero };
        var sum = BigInteger.Zero;

        for (var press = 0; frontier.Count > 0 && (maxPresses is null || press < maxPresses.Value); press++)
        {
            var nextFrontier = new List<BigInteger>();
            foreach (var value in frontier)
            {
                foreach (var button in buttons)
                {
                    var result = button(value);
                    if ((maxValue is null || result <= maxValue.Value) && reached.Add(result))
                    {
                        sum += result;
                        nextFrontier.Add(result);
                    }
                }
            }

            frontier = nextFrontier;
        }

        return sum;
    }

    private static Func<BigInteger, BigInteger> ParseButton(string label)
    {
        switch (label)
        {
            case "oct":
                return OctalDigits;
            case "bksp":
                return value => value / 10;
            case ['*', .. var factor]:
                var multiplier = BigInteger.Parse(factor, CultureInfo.InvariantCulture);
                return value => value * multiplier;
            case ['/', .. var divisorText]:
                var divisor = BigInteger.Parse(divisorText, CultureInfo.InvariantCulture);
                return value => value / divisor;
        }

        var arrow = label.IndexOf("->", StringComparison.Ordinal);
        if (arrow >= 0)
        {
            var from = label[..arrow];
            var to = label[(arrow + 2)..];
            return value => BigInteger.Parse(
                value.ToString(CultureInfo.InvariantCulture).Replace(from, to, StringComparison.Ordinal),
                CultureInfo.InvariantCulture);
        }

        var appended = BigInteger.Parse(label, CultureInfo.InvariantCulture);
        var place = BigInteger.Pow(10, label.Length);
        return value => value * place + appended;
    }

    private static BigInteger OctalDigits(BigInteger value)
    {
        BigInteger result = 0;
        BigInteger place = 1;
        while (value > 0)
        {
            value = BigInteger.DivRem(value, 8, out var digit);
            result += digit * place;
            place *= 10;
        }

        return result;
    }
}
