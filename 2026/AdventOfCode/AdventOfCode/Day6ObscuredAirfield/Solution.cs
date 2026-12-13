using System.Diagnostics;

namespace AdventOfCode.Day6ObscuredAirfield;

public class Solution : ISolution, IFromLines<AdjacencyList, Solution>
{
    public static int Day => 6;

    private readonly IReadOnlyDictionary<int, AdjacencyList> _graph;

    private Solution(IReadOnlyDictionary<int, AdjacencyList> graph)
    {
        _graph = graph;
    }

    public string SolvePart1()
    {
        var corners = _graph.Where(kvp => kvp.Value.Neighbors.Count == 2).Select(kvp => kvp.Key).ToList();
        foreach (var source in _graph.Where(kvp => kvp.Value.Neighbors.Count == 4))
        {
            var distance = new Dictionary<int, int>();
            var queue = new Queue<(int Current, int Distance)>();
            queue.Enqueue((source.Key, 0));
            distance[source.Key] = 0;
            while (queue.TryDequeue(out var current))
            {
                foreach (var neighbor in _graph[current.Current].Neighbors)
                {
                    if (!distance.ContainsKey(neighbor))
                    {
                        queue.Enqueue((neighbor, current.Distance + 1));
                        distance[neighbor] = current.Distance + 1;
                    }
                }
            }

            var cornerDistances = corners.Select(c => distance[c]).ToHashSet();
            if (cornerDistances.Count == 1)
            {
                return source.Key.ToString();
            }
        }

        return "invalid";
    }

    public string SolvePart2()
    {
        var corner = _graph.First(kvp => kvp.Value.Neighbors.Count == 2);
        var coordinates = BuildGrid(corner.Key);
        var singleRotate = Rotate(coordinates);
        var doubleRotate = Rotate(singleRotate);
        var tripleRotate = Rotate(singleRotate);
        var transpose = Transpose(coordinates);
        var transposeSingleRotate = Rotate(transpose);
        var transposeDoubleRotate = Rotate(transposeSingleRotate);
        var transposeTripleRotate = Rotate(transposeDoubleRotate);
        var variants = new[]
        {
            coordinates,
            singleRotate,
            doubleRotate,
            tripleRotate,
            transpose,
            transposeSingleRotate,
            transposeDoubleRotate,
            transposeTripleRotate
        };

        var targetAlignment = variants
            .Select(x => (Variant: x, Alignment: CheckAlignment(x)))
            .Single(x => x.Alignment != null);

        var target = targetAlignment.Variant[2026];

        return $"{target.Y + targetAlignment.Alignment!.Value.OffsetY},{target.X + targetAlignment.Alignment!.Value.OffsetX}";
    }

    private static (int OffsetX, int OffsetY)? CheckAlignment(Dictionary<int, (int X, int Y)> grid)
    {
        for (var x = 0; x < 100; x++)
        {
            for (var y = 0; y < 100; y++)
            {
                
                var one = grid[1];
                var two = grid[2];
                var three = grid[3];
                if (one.X == 30 - x
                    && one.Y == 47 - y
                    && two.X == 59 - x
                    && two.Y == 29 - y
                    && three.X == 35 - x
                    && three.Y == 56 - y)
                {
                    return (x, y);
                }
            }
        }

        return null;
    }

    private static Dictionary<int, (int X, int Y)> Rotate(Dictionary<int, (int X, int Y)> grid)
    {
        var max = grid.Max(x => x.Value.X);
        var result = new Dictionary<int, (int X, int Y)>();
        foreach (var kvp in grid)
        {
            var x = max - kvp.Value.Y;
            var y = kvp.Value.X;
            result[kvp.Key] = (x, y);
        }
        return result;
    }

    private static Dictionary<int, (int X, int Y)> Transpose(Dictionary<int, (int X, int Y)> grid)
    {
        var result = new Dictionary<int, (int X, int Y)>();
        foreach (var kvp in grid)
        {
            var x = kvp.Value.Y;
            var y = kvp.Value.X;
            result[kvp.Key] = (x, y);
        }
        return result;
    }

    private Dictionary<int, (int X, int Y)> BuildGrid(int zeroNode)
    {
        var coordinates = new Dictionary<int, (int X, int Y)>
        {
            { zeroNode, (0, 0) }
        };
        var queue = new Queue<(int Current, int From, Direction? Direction)>();
        var firstNeighbors = _graph[zeroNode].Neighbors.ToArray();
        queue.Enqueue((firstNeighbors[0], zeroNode, Direction.Right));
        coordinates[firstNeighbors[0]] = (1, 0);
        queue.Enqueue((firstNeighbors[1], zeroNode, Direction.Down));
        coordinates[firstNeighbors[1]] = (0, 1);
        while (queue.TryDequeue(out var current))
        {
            var currentCoordinates = coordinates[current.Current];
            var neighbors = _graph[current.Current].Neighbors.ToArray();
            foreach (var neighbor in neighbors)
            {
                if (coordinates.ContainsKey(neighbor))
                {
                    continue;
                }
                
                var neighborNeighbors = _graph[neighbor].Neighbors;

                if (neighbors.Length == 2 && neighborNeighbors.Count == 3 && current.Direction != null)
                {
                    var newDirection = current.Direction switch
                    {
                        Direction.Down => Direction.Right,
                        Direction.Right => Direction.Down,
                        _ => throw new UnreachableException("Should not be here")
                    };
                    queue.Enqueue((neighbor, current.Current, newDirection));
                    coordinates[neighbor] = newDirection switch
                    {
                        Direction.Down => (currentCoordinates.X, currentCoordinates.Y + 1),
                        Direction.Right => (currentCoordinates.X + 1, currentCoordinates.Y),
                        _ => throw new UnreachableException("Should not be here")
                    };
                }
                else if (neighborNeighbors.Count <= 3 && current.Direction != null)
                {
                    queue.Enqueue((neighbor, current.Current, current.Direction));
                    coordinates[neighbor] = current.Direction switch
                    {
                        Direction.Down => (currentCoordinates.X, currentCoordinates.Y + 1),
                        Direction.Right => (currentCoordinates.X + 1, currentCoordinates.Y),
                        _ => throw new UnreachableException("Should not be here")
                    };
                }
                else if (neighborNeighbors.Count == 4)
                {
                    var knownNeighbors = neighborNeighbors.Where(coordinates.ContainsKey).ToArray();
                    Debug.Assert(knownNeighbors.Length == 2);
                    
                    coordinates[neighbor] = (knownNeighbors.Max(x => coordinates[x].X), knownNeighbors.Max(x => coordinates[x].Y));
                    queue.Enqueue((neighbor, current.Current, null));
                }
            }
        }

        return coordinates;
    }

    public static AdjacencyList ParseLine(string line)
    {
        return AdjacencyList.Parse(line);
    }

    public static Solution Create(IReadOnlyList<AdjacencyList> items)
    {
        var graph = new Dictionary<int, AdjacencyList>();
        foreach (var adjacencyList in items)
        {
            if (graph.TryGetValue(adjacencyList.Node, out var existingList))
            {
                existingList.Neighbors.UnionWith(adjacencyList.Neighbors);
            }
            else
            {
                graph.Add(adjacencyList.Node, adjacencyList);
            }

            foreach (var neighbor in adjacencyList.Neighbors)
            {
                if (graph.TryGetValue(neighbor, out var neighborList))
                {
                    neighborList.Neighbors.Add(adjacencyList.Node);
                }
                else
                {
                    graph.Add(neighbor, new AdjacencyList(neighbor, [adjacencyList.Node]));
                }
            }
        }

        return new Solution(graph);
    }
}