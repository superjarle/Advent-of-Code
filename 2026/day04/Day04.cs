namespace AdventOfCode2026;

internal static class Day04
{
    public static object Part1(string input) => PuzzleInput.Lines(input)
        .Where(barcode => barcode.Length > 0)
        .Sum(barcode => (long)MinimumPeriod(barcode));

    public static object Part2(string input) => MinimumPeriod(string.Concat(PuzzleInput.Lines(input)));

    private static int MinimumPeriod(string barcode)
    {
        var colors = new char[barcode.Length];
        for (var period = 1; period < barcode.Length; period++)
        {
            colors.AsSpan(0, period).Clear();
            var matches = true;
            for (var position = 0; position < barcode.Length; position++)
            {
                var color = barcode[position];
                if (color == '?')
                {
                    continue;
                }

                var slot = position % period;
                if (colors[slot] != '\0' && colors[slot] != color)
                {
                    matches = false;
                    break;
                }

                colors[slot] = color;
            }

            if (matches)
            {
                return period;
            }
        }

        return barcode.Length;
    }
}
