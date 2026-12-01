using System.Globalization;

namespace AdventOfCode2026;

internal static class Day01
{
    public static object Part1(string input) => MultiplyThreeIds(input, mostCommon: true);

    public static object Part2(string input) => MultiplyThreeIds(input, mostCommon: false);

    private static long MultiplyThreeIds(string input, bool mostCommon)
    {
        var frequencies = PuzzleInput.Lines(input)
            .Select(line => long.Parse(line, CultureInfo.InvariantCulture))
            .CountBy(id => id);

        var ranked = mostCommon
            ? frequencies.OrderByDescending(entry => entry.Value)
            : frequencies.OrderBy(entry => entry.Value);

        return ranked.Take(3).Aggregate(1L, (product, entry) => product * entry.Key);
    }
}
