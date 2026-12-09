using AdventOfCode2026;

const string Usage = """
    Run from the 2026 directory.
      dotnet run -- session
      dotnet run -- download <day> [--refresh]
      dotnet run -- solve <day> [--example]
    """;

if (args.Length == 0 || args is ["--help"] or ["-h"])
{
    Console.WriteLine(Usage);
    return 0;
}

try
{
    if (args is ["session"])
    {
        WindowsSessionStore.PromptAndSave();
        Console.WriteLine("Saved the session using Windows Data Protection.");
        return 0;
    }

    if (args.Length is < 2 or > 3 || !int.TryParse(args[1], out var day) || day is < 1 or > 25)
    {
        Console.Error.WriteLine(Usage);
        return 1;
    }

    var folder = $"day{day:00}";
    var option = args.Length == 3 ? args[2] : null;
    switch (args[0])
    {
        case "download" when option is null or "--refresh":
            await PuzzleDownloader.DownloadAsync(day, folder, refresh: option == "--refresh");
            return 0;

        case "solve" when option is null or "--example":
            // Register new solutions here.
            (Func<string, object?> Part1, Func<string, object?> Part2)? solution = day switch
            {
                1 => (Day01.Part1, Day01.Part2),
                2 => (Day02.Part1, Day02.Part2),
                3 => (Day03.Part1, Day03.Part2),
                4 => (Day04.Part1, Day04.Part2),
                5 => (Day05.Part1, Day05.Part2),
                6 => (Day06.Part1, Day06.Part2),
                7 => (Day07.Part1, Day07.Part2),
                8 => (Day08.Part1, Day08.Part2),
                9 => (Day09.Part1, Day09.Part2),
                _ => null
            };

            if (solution is not { } parts)
            {
                Console.Error.WriteLine($"No solution is registered for day {day}. See README.md.");
                return 1;
            }

            var example = option == "--example";
            var path = Path.Combine(folder, example ? "example.txt" : "input.txt");
            if (!File.Exists(path))
            {
                var hint = example ? "Save the example input there." : $"Run dotnet run -- download {day}.";
                Console.Error.WriteLine($"File not found: {path}. {hint}");
                if (!example)
                {
                    Console.Error.WriteLine("Downloading personal input requires an Advent of Code session. See README.md.");
                }
                return 1;
            }

            var input = await File.ReadAllTextAsync(path);
            Console.WriteLine($"Part 1: {parts.Part1(input) ?? "Not implemented"}");
            Console.WriteLine($"Part 2: {parts.Part2(input) ?? "Not implemented"}");
            return 0;

        default:
            Console.Error.WriteLine(Usage);
            return 1;
    }
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException
    or HttpRequestException or OperationCanceledException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
