using System.Net;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

internal static class PuzzleDownloader
{
    private const int Year = 2026;
    private static readonly Uri Site = new("https://adventofcode.com");

    public static async Task DownloadAsync(int day, string folder, bool refresh)
    {
        var puzzlePath = Path.Combine(folder, "puzzle.html");
        var inputPath = Path.Combine(folder, "input.txt");
        var fetchPuzzle = refresh || !File.Exists(puzzlePath);
        var fetchInput = !File.Exists(inputPath);

        if (!fetchPuzzle && !fetchInput)
        {
            Console.WriteLine($"The puzzle description and input are already in {folder}.");
            return;
        }

        var unlock = new DateTimeOffset(Year, 12, day, 0, 0, 0, TimeSpan.FromHours(-5));
        if (DateTimeOffset.UtcNow < unlock)
        {
            throw new IOException($"Day {day} unlocks no earlier than {unlock.UtcDateTime:yyyy-MM-dd HH:mm} UTC.");
        }

        var session = Environment.GetEnvironmentVariable("AOC_SESSION")?.Trim();
        if (string.IsNullOrEmpty(session))
        {
            session = WindowsSessionStore.Read();
        }
        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        if (!string.IsNullOrEmpty(session))
        {
            try
            {
                handler.CookieContainer.Add(Site, new Cookie("session", session));
            }
            catch (CookieException)
            {
                throw new IOException("The session has an invalid format. Use the value of the session cookie from adventofcode.com.");
            }
        }

        using var client = new HttpClient(handler) { BaseAddress = Site, Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AdventOfCode2026/1.0 (+https://github.com/superjarle/advent-of-code)");

        var endpoint = $"/{Year}/day/{day}";
        if (fetchPuzzle)
        {
            var page = await FetchAsync(client, endpoint, "text/html");
            var articles = Regex.Matches(page, "<article\\s+class=\"day-desc\"[^>]*>.*?</article>", RegexOptions.Singleline);
            if (articles.Count == 0)
            {
                throw new IOException("The response from Advent of Code did not contain a puzzle description.");
            }

            var content = string.Join("\n", articles.Select(article => article.Value));
            var html = $"""
                <!doctype html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <base href="https://adventofcode.com{endpoint}">
                  <title>Advent of Code {Year} – Day {day}</title>
                </head>
                <body>
                  <p><a href="{endpoint}">Original puzzle</a></p>
                  {content}
                </body>
                </html>
                """;
            await SaveAsync(puzzlePath, html, overwrite: refresh);
            Console.WriteLine($"Saved the puzzle description to {puzzlePath}.");
        }

        if (fetchInput && string.IsNullOrEmpty(session))
        {
            Console.WriteLine("Run dotnet run -- session on Windows, or set AOC_SESSION, then download again to retrieve your personal input.");
        }
        else if (fetchInput)
        {
            var input = await FetchAsync(client, $"{endpoint}/input", "text/plain");
            await SaveAsync(inputPath, input);
            Console.WriteLine($"Saved your input to {inputPath}.");
        }
    }

    private static async Task<string> FetchAsync(HttpClient client, string path, string expectedMediaType)
    {
        using var response = await client.GetAsync(path);
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized
            or HttpStatusCode.Forbidden or HttpStatusCode.Found or HttpStatusCode.SeeOther)
        {
            throw new IOException("Advent of Code rejected the request. Check that the session cookie is still valid.");
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new IOException("Advent of Code could not find this puzzle. Check the calendar for available days.");
        }

        response.EnsureSuccessStatusCode();
        if (!string.Equals(response.Content.Headers.ContentType?.MediaType, expectedMediaType, StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException($"Advent of Code returned an unexpected response format for {path}.");
        }

        var content = await response.Content.ReadAsStringAsync();
        return content.Length > 0 ? content : throw new IOException($"Advent of Code returned an empty response for {path}.");
    }

    private static async Task SaveAsync(string path, string content, bool overwrite = false)
    {
        var folder = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(folder);
        var temporaryPath = Path.Combine(folder, $".aoc-{Guid.NewGuid():N}.tmp");
        try
        {
            await File.WriteAllTextAsync(temporaryPath, content);
            File.Move(temporaryPath, path, overwrite);
        }
        catch (IOException) when (!overwrite && File.Exists(path))
        {
            // Another download saved the file first.
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
