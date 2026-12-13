namespace AdventOfCode.Day6ObscuredAirfield;

public record AdjacencyList(int Node, HashSet<int> Neighbors)
{
    public static AdjacencyList Parse(string input)
    {
        var split = input.Split('-');
        var node = int.Parse(split[0]);
        var neighbors = split[1].Split(',').Select(int.Parse).ToHashSet();
        return new AdjacencyList(node, neighbors);
    }
}