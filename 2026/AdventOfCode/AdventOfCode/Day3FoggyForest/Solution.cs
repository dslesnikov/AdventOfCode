namespace AdventOfCode.Day3FoggyForest;

public enum Position
{
    Ground,
    Tree
}

public class Solution : ISolution, IFromLines<IReadOnlyList<Position>, Solution>
{
    public static int Day => 3;

    private readonly IReadOnlyList<IReadOnlyList<Position>> _map;

    private Solution(IReadOnlyList<IReadOnlyList<Position>> map)
    {
        _map = map;
    }

    public string SolvePart1()
    {
        var maxSquareSize = Math.Min(_map[0].Count, _map.Count);
        var totalSquares = 0;
        for (var squareSize = 2; squareSize <= maxSquareSize; squareSize++)
        {
            for (var y = 0; y <= _map.Count - squareSize; y++)
            {
                for (var x = 0; x <= _map[y].Count - squareSize; x++)
                {
                    if (_map[y][x] == Position.Tree
                        && _map[y][x + squareSize - 1] == Position.Tree
                        && _map[y + squareSize - 1][x] == Position.Tree
                        && _map[y + squareSize - 1][x + squareSize - 1] == Position.Tree)
                    {
                        totalSquares++;
                    }
                        
                }
            }
        }
        return totalSquares.ToString();
    }

    public string SolvePart2()
    {
        var maxSquareSize = Math.Min(_map[0].Count, _map.Count);
        var totalSquares = 0;
        for (var squareSize = 2; squareSize <= maxSquareSize; squareSize++)
        {
            for (var y = 0; y <= _map.Count - squareSize; y++)
            {
                for (var x = 0; x <= _map[y].Count - squareSize; x++)
                {
                    totalSquares += CountRotations(x, y, squareSize);
                }
            }
        }
        return totalSquares.ToString();
    }

    private int CountRotations(int x, int y, int squareSize)
    {
        var result = 0;
        for (var rotation = 0; rotation < squareSize - 1; rotation++)
        {
            if (_map[y][x + rotation] == Position.Tree
                && _map[y + rotation][x + squareSize - 1] == Position.Tree
                && _map[y + squareSize - 1 - rotation][x] == Position.Tree
                && _map[y + squareSize - 1][x + squareSize - 1 - rotation] == Position.Tree)
            {
                result++;
            }
        }
        return result;
    }

    public static IReadOnlyList<Position> ParseLine(string line)
    {
        return [.. line.Select(c => c == '.' ? Position.Ground : Position.Tree)];
    }

    public static Solution Create(IReadOnlyList<IReadOnlyList<Position>> items)
    {
        return new Solution(items);
    }
}