namespace AdventOfCode2026;

internal static class Day03
{
    public static object Part1(string input)
    {
        var grid = PuzzleInput.Grid(input);
        long squares = 0;

        for (var row = 0; row < grid.Length - 1; row++)
        {
            var top = grid[row];
            for (var col = 0; col < top.Length - 1; col++)
            {
                if (top[col] != '#')
                {
                    continue;
                }

                var maxSide = Math.Min(grid.Length - row - 1, top.Length - col - 1);
                for (var side = 1; side <= maxSide; side++)
                {
                    var right = col + side;
                    var bottom = grid[row + side];
                    if (top[right] == '#' && right < bottom.Length && bottom[col] == '#' && bottom[right] == '#')
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    public static object Part2(string input)
    {
        var grid = PuzzleInput.Grid(input);
        var trees = new List<(int Row, int Col)>();
        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == '#')
                {
                    trees.Add((row, col));
                }
            }
        }

        long squares = 0;
        for (var first = 0; first < trees.Count; first++)
        {
            var (row, col) = trees[first];
            for (var second = first + 1; second < trees.Count; second++)
            {
                var (endRow, endCol) = trees[second];
                var rowOffset = endRow - row;
                var colOffset = endCol - col;

                // In clockwise order, exactly one edge goes right without going up.
                if (colOffset > 0 &&
                    IsTree(grid, row + colOffset, col - rowOffset) &&
                    IsTree(grid, endRow + colOffset, endCol - rowOffset))
                {
                    squares++;
                }
            }
        }

        return squares;
    }

    private static bool IsTree(char[][] grid, int row, int col) =>
        row >= 0 && row < grid.Length && col >= 0 && col < grid[row].Length && grid[row][col] == '#';
}
