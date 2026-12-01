# Advent of Code 2026 in C#

This project uses .NET 10 and the standard library. Run the commands below from the `2026` directory.

## Download a puzzle

```powershell
dotnet run -- download 1
```

This command saves the available puzzle description to `day01/puzzle.html`, which you can open in a browser. To download your personal input to `day01/input.txt`, sign in to [Advent of Code](https://adventofcode.com/2026) and use your browser’s developer tools to copy the value of the `session` cookie for `adventofcode.com`. In PowerShell, run the first line below, paste the value at the masked prompt, and press Enter before running the download command.

```powershell
$env:AOC_SESSION = [System.Net.NetworkCredential]::new('', (Read-Host 'AoC session' -AsSecureString)).Password
dotnet run -- download 1
```

Downloads reuse existing files. After unlocking part 2 on the website, run `dotnet run -- download 1 --refresh` with `AOC_SESSION` set to update the puzzle description. Git ignores puzzle descriptions and input files in line with the [Advent of Code guidelines](https://adventofcode.com/about#faq_copy).

## Run a solution

The day 1 solution is in `day01/Day01.cs`. Both `Part1` and `Part2` receive the entire input as a `string` and can return a number or a string. To run the solution against the puzzle’s example, save the example input to `day01/example.txt`.

```powershell
dotnet run -- solve 1 --example
dotnet run -- solve 1
```

## Add a day

For day 2, run `dotnet run -- download 2` and copy `day01/Day01.cs` to `day02/Day02.cs`. Rename the class to `Day02`, replace the implementations of `Part1` and `Part2`, and add `2 => (Day02.Part1, Day02.Part2),` to the day switch in `Program.cs`.

## Input helpers

| Function | Behavior |
| --- | --- |
| `PuzzleInput.Lines(input)` | Splits input into lines, preserving spaces and blank lines. |
| `PuzzleInput.Blocks(input)` | Groups lines into blocks separated by blank lines. |
| `PuzzleInput.Numbers(line)` | Extracts integers with optional signs as `long` values. For ranges such as `12-34`, split on the hyphen first. |
| `PuzzleInput.Grid(input)` | Builds a character grid indexed by `grid[row][col]`. |
| `PuzzleInput.Neighbors(grid, row, col)` | Returns adjacent positions within the grid. Pass `diagonals: true` to include diagonal neighbors. |
