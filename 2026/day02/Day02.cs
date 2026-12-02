namespace AdventOfCode2026;

internal static class Day02
{
    private const string Colors = "roygbv";

    public static object Part1(string input)
    {
        var currentColor = 0;
        long distance = 0;

        foreach (var instruction in input.AsSpan().Trim())
        {
            var nextColor = ColorIndex(instruction);

            // Choose the forward distance in the range 1 through 6, even for the same color.
            distance += (nextColor - currentColor + Colors.Length - 1) % Colors.Length + 1;
            currentColor = nextColor;
        }

        return distance;
    }

    public static object Part2(string input)
    {
        var instructions = input.AsSpan().Trim();
        var remaining = new int[Colors.Length];
        foreach (var instruction in instructions)
        {
            remaining[ColorIndex(instruction)]++;
        }

        var currentColor = 0;
        long distance = 0;
        for (var move = 0; move < instructions.Length; move++)
        {
            for (var step = Colors.Length; step >= 1; step--)
            {
                var nextColor = (currentColor + step) % Colors.Length;
                if (remaining[nextColor] == 0)
                {
                    continue;
                }

                remaining[nextColor]--;
                distance += step;
                currentColor = nextColor;
                break;
            }
        }

        return distance;
    }

    private static int ColorIndex(char instruction)
    {
        var index = Colors.IndexOf(instruction);
        return index >= 0 ? index : throw new InvalidDataException($"Unknown waypoint color '{instruction}'.");
    }
}
