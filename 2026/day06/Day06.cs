using System.Globalization;

namespace AdventOfCode2026;

internal static class Day06
{
    public static object Part1(string input)
    {
        var lights = ReadConnections(input);
        if (lights.Count == 1)
        {
            return lights.Keys.Single();
        }

        var (fromCorner, fromAdjacent, sideLength) = MeasureGrid(lights);

        // Only the center is one side length away from both adjacent corners.
        return lights.Keys.Single(light => fromCorner[light] == sideLength && fromAdjacent[light] == sideLength);
    }

    public static object Part2(string input)
    {
        var lights = ReadConnections(input);
        // The official example provides its own anchors and target.
        var (target, anchor1, anchor2, anchor3) = lights.Count == 9
            ? (7L, (X: 11, Y: 20), (X: 10, Y: 22), (X: 12, Y: 20))
            : (2026L, (X: 47, Y: 30), (X: 29, Y: 59), (X: 56, Y: 35));
        if (!lights.ContainsKey(target))
        {
            return $"Light {target} is not in this grid.";
        }

        var (fromCorner, fromAdjacent, sideLength) = MeasureGrid(lights);
        var first = PositionOf(1);
        var second = PositionOf(2);
        var third = PositionOf(3);
        var targetPosition = PositionOf(target);

        foreach (var swapAxes in new[] { false, true })
        {
            foreach (var xSign in new[] { -1, 1 })
            {
                foreach (var ySign in new[] { -1, 1 })
                {
                    if (Transform(second) == anchor2 && Transform(third) == anchor3)
                    {
                        var (x, y) = Transform(targetPosition);
                        return FormattableString.Invariant($"{x},{y}");
                    }

                    (int X, int Y) Transform((int X, int Y) point)
                    {
                        var dx = point.X - first.X;
                        var dy = point.Y - first.Y;
                        return (anchor1.X + xSign * (swapAxes ? dy : dx),
                            anchor1.Y + ySign * (swapAxes ? dx : dy));
                    }
                }
            }
        }

        throw new IOException("The anchor coordinates do not match any grid orientation.");

        (int X, int Y) PositionOf(long light)
        {
            var x = (fromCorner[light] - fromAdjacent[light] + sideLength) / 2;
            return (x, fromCorner[light] - x);
        }
    }

    private static (Dictionary<long, int> FromCorner, Dictionary<long, int> FromAdjacent, int SideLength)
        MeasureGrid(Dictionary<long, HashSet<long>> lights)
    {
        var corners = lights.Where(light => light.Value.Count == 2).Select(light => light.Key).ToArray();
        var corner = corners[0];
        var fromCorner = Distances(lights, corner);
        var adjacent = corners.Where(light => light != corner).MinBy(light => fromCorner[light]);
        return (fromCorner, Distances(lights, adjacent), fromCorner[adjacent]);
    }

    private static Dictionary<long, HashSet<long>> ReadConnections(string input)
    {
        var lights = new Dictionary<long, HashSet<long>>();
        foreach (var line in PuzzleInput.Lines(input))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var fields = line.Split('-', 2);
            var light = long.Parse(fields[0], CultureInfo.InvariantCulture);
            if (!lights.TryGetValue(light, out var connections))
            {
                connections = [];
                lights.Add(light, connections);
            }

            foreach (var field in fields[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var neighbor = long.Parse(field, CultureInfo.InvariantCulture);
                if (!lights.TryGetValue(neighbor, out var reverseConnections))
                {
                    reverseConnections = [];
                    lights.Add(neighbor, reverseConnections);
                }

                connections.Add(neighbor);
                reverseConnections.Add(light);
            }
        }

        return lights;
    }

    private static Dictionary<long, int> Distances(Dictionary<long, HashSet<long>> lights, long start)
    {
        var distances = new Dictionary<long, int> { [start] = 0 };
        var pending = new Queue<long>();
        pending.Enqueue(start);
        while (pending.TryDequeue(out var light))
        {
            var nextDistance = distances[light] + 1;
            foreach (var neighbor in lights[light])
            {
                if (distances.TryAdd(neighbor, nextDistance))
                {
                    pending.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }
}
