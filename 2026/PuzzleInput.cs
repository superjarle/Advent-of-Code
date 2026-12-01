using System.Globalization;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

internal static class PuzzleInput
{
    public static string[] Lines(string input)
    {
        var lines = new List<string>();
        using var reader = new StringReader(input);
        while (reader.ReadLine() is { } line)
        {
            lines.Add(line);
        }

        return lines.ToArray();
    }

    public static string[][] Blocks(string input)
    {
        var blocks = new List<string[]>();
        var block = new List<string>();
        foreach (var line in Lines(input))
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                block.Add(line);
            }
            else if (block.Count > 0)
            {
                blocks.Add(block.ToArray());
                block.Clear();
            }
        }

        if (block.Count > 0)
        {
            blocks.Add(block.ToArray());
        }

        return blocks.ToArray();
    }

    public static long[] Numbers(string text) => Regex.Matches(text, @"[+-]?[0-9]+")
        .Select(match => long.Parse(match.Value, CultureInfo.InvariantCulture))
        .ToArray();

    public static char[][] Grid(string input) => Lines(input).Select(line => line.ToCharArray()).ToArray();

    public static IEnumerable<(int Row, int Col)> Neighbors(char[][] grid, int row, int col, bool diagonals = false)
    {
        for (var r = Math.Max(0, row - 1); r <= row + 1 && r < grid.Length; r++)
        {
            for (var c = Math.Max(0, col - 1); c <= col + 1 && c < grid[r].Length; c++)
            {
                if ((r != row || c != col) && (diagonals || r == row || c == col))
                {
                    yield return (r, c);
                }
            }
        }
    }
}
