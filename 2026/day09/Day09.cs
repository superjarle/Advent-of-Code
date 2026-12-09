namespace AdventOfCode2026;

internal static class Day09
{
    private const int Up = 1;
    private const int Right = 2;
    private const int Down = 4;
    private const int Left = 8;

    private static readonly (int Row, int Col, int Out, int In)[] Directions =
        [(0, 1, Right, Left), (1, 0, Down, Up)];

    private static readonly Dictionary<char, (int Edges, int PrintTime)> Shapes = new()
    {
        ['|'] = (Up | Down, 2),
        ['-'] = (Left | Right, 3),
        ['F'] = (Down | Right, 5),
        ['7'] = (Down | Left, 7),
        ['L'] = (Up | Right, 11),
        ['J'] = (Up | Left, 13)
    };

    private static readonly Dictionary<int, int> PrintTimes =
        Shapes.Values.ToDictionary(shape => shape.Edges, shape => shape.PrintTime);

    public static object Part1(string input) => Repair(input, singleLoop: false);

    public static object Part2(string input) => Repair(input, singleLoop: true);

    private static long Repair(string input, bool singleLoop)
    {
        var board = PuzzleInput.Grid(input);
        var positions = new List<(int Row, int Col)>();
        var index = new Dictionary<(int Row, int Col), int>();
        for (var row = 0; row < board.Length; row++)
        {
            for (var col = 0; col < board[row].Length; col++)
            {
                if (board[row][col] != '#')
                {
                    index.Add((row, col), positions.Count);
                    positions.Add((row, col));
                }
            }
        }

        var required = new int[positions.Count];
        var allowed = new int[positions.Count];
        var parents = Enumerable.Range(0, positions.Count).ToArray();
        var sizes = new int[positions.Count];
        Array.Fill(sizes, 1);
        var incident = new List<Edge>[positions.Count];
        var pending = new Queue<int>();
        for (var i = 0; i < positions.Count; i++)
        {
            incident[i] = [];
            pending.Enqueue(i);
        }

        var edges = new List<Edge>();
        for (var first = 0; first < positions.Count; first++)
        {
            var (row, col) = positions[first];
            var tile = board[row][col];
            foreach (var (dr, dc, outgoing, incoming) in Directions)
            {
                if (!index.TryGetValue((row + dr, col + dc), out var second))
                {
                    continue;
                }

                var neighbor = board[row + dr][col + dc];
                if ((tile != '.' && (Shapes[tile].Edges & outgoing) == 0) ||
                    (neighbor != '.' && (Shapes[neighbor].Edges & incoming) == 0))
                {
                    continue;
                }

                var edge = new Edge(first, second, outgoing, incoming);
                edges.Add(edge);
                incident[first].Add(edge);
                incident[second].Add(edge);
                allowed[first] |= outgoing;
                allowed[second] |= incoming;
                if (tile != '.' || neighbor != '.')
                {
                    Decide(edge, connect: true);
                }
            }
        }

        do
        {
            while (pending.TryDequeue(out var tile))
            {
                var confirmed = Degree(required[tile]);
                var possible = Degree(allowed[tile]);
                if (confirmed > 2 || possible < 2)
                {
                    throw new IOException("A trace cannot have exactly two connections.");
                }

                if (confirmed != 2 && possible != 2)
                {
                    continue;
                }

                foreach (var edge in incident[tile])
                {
                    if (IsUndecided(edge))
                    {
                        Decide(edge, connect: confirmed != 2);
                    }
                }
            }

            if (singleLoop)
            {
                foreach (var edge in edges)
                {
                    if (IsUndecided(edge) && ClosesEarly(edge))
                    {
                        Decide(edge, connect: false);
                    }
                }
            }
        } while (pending.Count > 0);

        long printTime = 0;
        for (var i = 0; i < positions.Count; i++)
        {
            var (row, col) = positions[i];
            if (PrintTimes.TryGetValue(required[i], out var time))
            {
                printTime += time * (1L + row + 1000L * col);
            }
            else if (singleLoop)
            {
                throw new IOException("The traces could not be resolved into one closed circuit.");
            }
        }

        return printTime;

        bool IsUndecided(Edge edge) => (allowed[edge.First] & ~required[edge.First] & edge.Out) != 0;

        bool ClosesEarly(Edge edge)
        {
            var root = Find(edge.First);
            return root == Find(edge.Second) && sizes[root] < positions.Count;
        }

        void Decide(Edge edge, bool connect)
        {
            var (first, second, outgoing, incoming) = edge;
            if (connect)
            {
                if (singleLoop)
                {
                    JoinSegments(edge);
                }

                required[first] |= outgoing;
                required[second] |= incoming;
            }
            else
            {
                allowed[first] &= ~outgoing;
                allowed[second] &= ~incoming;
            }

            pending.Enqueue(first);
            pending.Enqueue(second);
        }

        int Find(int vertex)
        {
            while (parents[vertex] != vertex)
            {
                parents[vertex] = parents[parents[vertex]];
                vertex = parents[vertex];
            }

            return vertex;
        }

        void JoinSegments(Edge edge)
        {
            var first = Find(edge.First);
            var second = Find(edge.Second);
            if (first == second)
            {
                if (sizes[first] < positions.Count)
                {
                    throw new IOException("The traces close a circuit before reaching every tile.");
                }
            }
            else
            {
                if (sizes[first] < sizes[second])
                {
                    (first, second) = (second, first);
                }

                parents[second] = first;
                sizes[first] += sizes[second];
            }
        }
    }

    private static int Degree(int edges) => System.Numerics.BitOperations.PopCount((uint)edges);

    private readonly record struct Edge(int First, int Second, int Out, int In);
}
