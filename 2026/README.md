# Advent of Code 2026 in C#

This project uses .NET 10 and the standard library. Run the commands below from the `2026` directory.

## Download a puzzle

On Windows, save your Advent of Code session once for use in later downloads.

```powershell
dotnet run -- session
```

Sign in to Advent of Code and copy the value of the `session` cookie for `adventofcode.com` from your browser’s developer tools. Paste it at the hidden prompt. The command saves it in `%LOCALAPPDATA%\AdventOfCode\session.dpapi`, encrypted for your Windows account on this computer. If the session expires, run `dotnet run -- session` again to replace it. [Advent of Code](https://adventofcode.com/2026)

```powershell
dotnet run -- download 2
```

The download saves the puzzle description to `day02/puzzle.html` and your input to `day02/input.txt`. Existing files are reused. After unlocking part 2, run `dotnet run -- download 2 --refresh` to update the description.

To use a session for a single terminal session, set `AOC_SESSION` before downloading. Its value takes precedence over the saved session.

Git ignores puzzle descriptions and input files in line with the Advent of Code guidelines. [Advent of Code guidelines](https://adventofcode.com/about#faq_copy)

## Run a solution

Each day’s solution is in its own directory. Both `Part1` and `Part2` receive the entire input as a `string` and can return a number or a string. To run day 2 against the puzzle’s example, save the example input to `day02/example.txt`.

```powershell
dotnet run -- solve 2 --example
dotnet run -- solve 2
```

## Add a day

For day 3, download the puzzle and copy `day02/Day02.cs` to `day03/Day03.cs`. Rename the class to `Day03`, replace the implementations of `Part1` and `Part2`, and add `3 => (Day03.Part1, Day03.Part2),` to the day switch in `Program.cs`.

## Input helpers

| Function | Behavior |
| --- | --- |
| `PuzzleInput.Lines(input)` | Splits input into lines, preserving spaces and blank lines. |
| `PuzzleInput.Blocks(input)` | Groups lines into blocks separated by blank lines. |
| `PuzzleInput.Numbers(line)` | Extracts integers with optional signs as `long` values. For ranges such as `12-34`, split on the hyphen first. |
| `PuzzleInput.Grid(input)` | Builds a character grid indexed by `grid[row][col]`. |
| `PuzzleInput.Neighbors(grid, row, col)` | Returns adjacent positions within the grid. Pass `diagonals: true` to include diagonal neighbors. |
