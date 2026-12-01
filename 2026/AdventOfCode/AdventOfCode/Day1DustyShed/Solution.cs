namespace AdventOfCode.Day1DustyShed;

public class Solution : ISolution, IFromLines<int, Solution>
{
    public static int Day => 1;

    private readonly IReadOnlyList<int> _ids;

    private Solution(IReadOnlyList<int> ids)
    {
        _ids = ids;
    }

    public string SolvePart1()
    {
        var frequencies = CalculateFrequencies();

        var topThree = frequencies.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        return (topThree[0] * topThree[1] * topThree[2]).ToString();
    }

    public string SolvePart2()
    {
        var frequencies = CalculateFrequencies();

        var topThree = frequencies.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        return (topThree[0] * topThree[1] * topThree[2]).ToString();
    }

    private Dictionary<int, int> CalculateFrequencies()
    {
        var frequencies = new Dictionary<int, int>();
        foreach (var id in _ids)
        {
            if (frequencies.TryGetValue(id, out int frequency))
            {
                frequencies[id] = frequency + 1;
            }
            else
            {
                frequencies[id] = 1;
            }
        }

        return frequencies;
    }

    public static int ParseLine(string line)
    {
        return int.Parse(line);
    }

    public static Solution Create(IReadOnlyList<int> items)
    {
        return new Solution(items);
    }
}