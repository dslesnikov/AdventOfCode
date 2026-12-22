namespace AdventOfCode.Day8WordPass;

public class Solution : ISolution, IFromText<Solution>
{
    public static int Day => 8;

    private readonly string _seed;
    private readonly int _start;
    private readonly int _length;

    private Solution(string seed, int start, int length)
    {
        _seed = seed;
        _start = start;
        _length = length;
    }

    public string SolvePart1()
    {
        return BuildPassword(0);
    }

    public string SolvePart2()
    {
        return BuildPassword(100000000000000L);
    }

    private string BuildPassword(long startIndex)
    {
        var password = new char[_length];
        for (var i = 0; i < _length; i++)
        {
            var index = startIndex + _start + i - 1;
            while (index >= _seed.Length)
            {
                var step = CalculateStep(index, _seed.Length);
                var minIndex = MaxIndex(step - 1, _seed.Length) + 1;
                var relative = index - minIndex;
                index = (step - 1) * 2 - relative;
            }

            password[i] = _seed[(int)index];
        }
        return new string(password);
    }

    private static long MaxIndex(long step, long seedLength)
    {
        return step * (step + 1) / 2 + seedLength - 1;
    }

    private static long CalculateStep(long index, long seedLength)
    {
        return (long)Math.Ceiling((Math.Sqrt((index - seedLength + 1) * 8 + 1) - 1) / 2);
    }

    public static Solution Create(string input)
    {
        var lines = input.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
        var seed = lines[0].Split(' ')[1];
        var start = int.Parse(lines[1].Split(' ')[2]);
        var length = int.Parse(lines[2].Split(' ')[2]);
        return new Solution(seed, start, length);
    }
}