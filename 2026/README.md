# Advent of Code 2026 in C#

This project uses .NET 10 and the standard library. 


Git ignores puzzle descriptions and input files in line with the Advent of Code guidelines. [Advent of Code guidelines](https://adventofcode.com/about#faq_copy)


## Input helpers

| Function | Behavior |
| --- | --- |
| `PuzzleInput.Lines(input)` | Splits input into lines, preserving spaces and blank lines. |
| `PuzzleInput.Blocks(input)` | Groups lines into blocks separated by blank lines. |
| `PuzzleInput.Numbers(line)` | Extracts integers with optional signs as `long` values. For ranges such as `12-34`, split on the hyphen first. |
| `PuzzleInput.Grid(input)` | Builds a character grid indexed by `grid[row][col]`. |
| `PuzzleInput.Neighbors(grid, row, col)` | Returns adjacent positions within the grid. Pass `diagonals: true` to include diagonal neighbors. |
