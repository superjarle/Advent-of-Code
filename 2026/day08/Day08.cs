using System.Globalization;

namespace AdventOfCode2026;

internal static class Day08
{
    public static object Part1(string input) => ReadPassword(input, startShift: 0);

    public static object Part2(string input) => ReadPassword(input, startShift: 100_000_000_000_000);

    private static string ReadPassword(string input, long startShift)
    {
        var parameters = PuzzleInput.Lines(input)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(':', 2, StringSplitOptions.TrimEntries))
            .ToDictionary(fields => fields[0], fields => fields[1], StringComparer.Ordinal);
        var seed = parameters["Seed"];
        var start = checked(long.Parse(parameters["Password start"], CultureInfo.InvariantCulture) - 1 + startShift);
        var length = int.Parse(parameters["Password length"], CultureInfo.InvariantCulture);
        var password = new char[length];
        for (var i = 0; i < password.Length; i++)
        {
            password[i] = ReadLetter(seed, checked(start + i));
        }

        return new string(password);
    }

    private static char ReadLetter(string seed, long index)
    {
        while (index >= seed.Length)
        {
            var step = FindStep(index - seed.Length + 1);
            var lengthBeforeStep = seed.Length + (long)AddedLetters(step - 1);

            // Each appended block copies the earlier letters backwards from index 2 * step - 2.
            index = 2 * step - 2 - (index - lengthBeforeStep);
        }

        return seed[(int)index];
    }

    private static long FindStep(long requiredLetters)
    {
        long first = 1;
        var last = requiredLetters;
        while (first < last)
        {
            var middle = first + (last - first) / 2;
            if (AddedLetters(middle) < requiredLetters)
            {
                first = middle + 1;
            }
            else
            {
                last = middle;
            }
        }

        return first;
    }

    private static Int128 AddedLetters(long step) => (Int128)step * ((Int128)step + 1) / 2;
}
