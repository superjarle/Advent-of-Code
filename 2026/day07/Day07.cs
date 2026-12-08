using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026;

internal static class Day07
{
    public static object Part1(string input)
    {
        var instructions = ReadInstructions(input).ToArray();
        var resolved = new Dictionary<string, (decimal X, decimal Y)>(StringComparer.Ordinal);

        (decimal X, decimal Y) shovel;
        while (!resolved.TryGetValue("SHOVEL", out shovel))
        {
            var previousCount = resolved.Count;
            foreach (var (name, rule) in instructions)
            {
                if (!resolved.ContainsKey(name) && Resolve(rule, resolved) is { } position)
                {
                    resolved.Add(name, position);
                }
            }

            if (resolved.Count == previousCount)
            {
                throw new IOException("The instructions do not determine the location of SHOVEL.");
            }
        }

        return FormattableString.Invariant($"{shovel.X:0.############################},{shovel.Y:0.############################}");
    }

    public static object Part2(string input)
    {
        const string target = "X";
        var pivots = new Dictionary<string, Equation>(StringComparer.Ordinal);

        foreach (var (name, rule) in ReadInstructions(input))
        {
            var equation = ReadEquation(name, rule);
            while (equation.Terms.Count > 0)
            {
                // Eliminate every other variable before using X as a pivot.
                var variable = equation.Terms.Keys.Where(key => key != target).Min(StringComparer.Ordinal) ?? target;
                if (!pivots.TryGetValue(variable, out var pivot))
                {
                    pivots.Add(variable, equation);
                    break;
                }

                equation = Eliminate(equation, pivot, variable);
            }
        }

        return pivots.TryGetValue(target, out var solution)
            ? $"{FormatCoordinate(solution.X, solution.Terms[target])},{FormatCoordinate(solution.Y, solution.Terms[target])}"
            : "X is not determined by these instructions.";
    }

    private static IEnumerable<(string Name, string Rule)> ReadInstructions(string input) => PuzzleInput.Lines(input)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(line => line.Split(" is ", 2, StringSplitOptions.None))
        .Select(fields => (fields[0], fields[1]));

    private static Equation ReadEquation(string name, string rule)
    {
        var terms = new Dictionary<string, BigInteger>(StringComparer.Ordinal);
        if (rule.StartsWith("at ", StringComparison.Ordinal))
        {
            var (x, y) = ReadPoint<BigInteger>(rule[3..]);
            terms.Add(name, BigInteger.One);
            return new Equation(terms, x, y);
        }

        if (rule.StartsWith("between ", StringComparison.Ordinal))
        {
            var ends = rule[8..].Split(" and ", 2, StringSplitOptions.None);
            terms.Add(name, 2);
            AddTerm(terms, ends[0], -1);
            AddTerm(terms, ends[1], -1);
            return new Equation(terms, 0, 0);
        }

        var fields = rule.Split(" from ", 2, StringSplitOptions.None);
        var (dx, dy) = ReadPoint<BigInteger>(fields[0]);
        terms.Add(name, BigInteger.One);
        AddTerm(terms, fields[1], -1);
        return new Equation(terms, dx, dy);
    }

    private static Equation Eliminate(Equation equation, Equation pivot, string variable)
    {
        var common = BigInteger.GreatestCommonDivisor(pivot.Terms[variable], equation.Terms[variable]);
        var rowScale = pivot.Terms[variable] / common;
        var pivotScale = equation.Terms[variable] / common;
        var terms = equation.Terms.ToDictionary(term => term.Key, term => term.Value * rowScale, StringComparer.Ordinal);
        foreach (var (name, coefficient) in pivot.Terms)
        {
            AddTerm(terms, name, -coefficient * pivotScale);
        }

        var x = equation.X * rowScale - pivot.X * pivotScale;
        var y = equation.Y * rowScale - pivot.Y * pivotScale;
        var divisor = BigInteger.GreatestCommonDivisor(x, y);
        foreach (var coefficient in terms.Values)
        {
            divisor = BigInteger.GreatestCommonDivisor(divisor, coefficient);
        }

        if (divisor > 1)
        {
            foreach (var name in terms.Keys.ToArray())
            {
                terms[name] /= divisor;
            }

            x /= divisor;
            y /= divisor;
        }

        return new Equation(terms, x, y);
    }

    private static void AddTerm(Dictionary<string, BigInteger> terms, string name, BigInteger coefficient)
    {
        var total = terms.GetValueOrDefault(name) + coefficient;
        if (total == 0)
        {
            terms.Remove(name);
        }
        else
        {
            terms[name] = total;
        }
    }

    private static string FormatCoordinate(BigInteger numerator, BigInteger denominator)
    {
        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        numerator /= divisor;
        denominator /= divisor;
        return denominator == BigInteger.One
            ? numerator.ToString(CultureInfo.InvariantCulture)
            : FormattableString.Invariant($"{numerator}/{denominator}");
    }

    private static (decimal X, decimal Y)? Resolve(string rule, Dictionary<string, (decimal X, decimal Y)> resolved)
    {
        if (rule.StartsWith("at ", StringComparison.Ordinal))
        {
            return ReadPoint<decimal>(rule[3..]);
        }

        if (rule.StartsWith("between ", StringComparison.Ordinal))
        {
            var ends = rule[8..].Split(" and ", 2, StringSplitOptions.None);
            if (!resolved.TryGetValue(ends[0], out var first) || !resolved.TryGetValue(ends[1], out var second))
            {
                return null;
            }

            return ((first.X + second.X) / 2, (first.Y + second.Y) / 2);
        }

        var fields = rule.Split(" from ", 2, StringSplitOptions.None);
        if (!resolved.TryGetValue(fields[1], out var origin))
        {
            return null;
        }

        var offset = ReadPoint<decimal>(fields[0]);
        return (origin.X + offset.X, origin.Y + offset.Y);
    }

    private static (T X, T Y) ReadPoint<T>(string text) where T : IParsable<T>
    {
        var fields = text.Split(',', 2);
        return (T.Parse(fields[0], CultureInfo.InvariantCulture), T.Parse(fields[1], CultureInfo.InvariantCulture));
    }

    private sealed record Equation(Dictionary<string, BigInteger> Terms, BigInteger X, BigInteger Y);
}
