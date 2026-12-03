using System.Runtime.CompilerServices;

namespace AdventOfCode.Day2FulminatingFarmland;

public enum Colors
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Violet
}

public class Solution : ISolution, IFromText<Solution>
{
    public static int Day => 2;
    private readonly IReadOnlyList<Colors> _program;

    private Solution(IReadOnlyList<Colors> program)
    {
        _program = program;
    }

    public string SolvePart1()
    {
        var current = Colors.Red;
        var distance = 0;
        var totalColors = Enum.GetValuesAsUnderlyingType<Colors>().Length;
        foreach (var target in _program)
        {
            if (target <= current)
            {
                distance += totalColors - (int)current + (int)target;
            }
            else
            {
                distance += target - current;
            }
            current = target;
        }
        return distance.ToString();
    }

    public string SolvePart2()
    {
        var current = Colors.Red;
        var distance = 0;
        var totalColors = Enum.GetValuesAsUnderlyingType<Colors>().Length;
        var sortedProgram = _program.OrderBy(color => color == Colors.Red ? 0 : totalColors - (int)color).ToArray();
        foreach (var target in sortedProgram)
        {
            if (target <= current)
            {
                distance += totalColors - (int)current + (int)target;
            }
            else
            {
                distance += target - current;
            }
            current = target;
        }
        return distance.ToString();
    }

    public static Solution Create(string input)
    {
        var commands = input
            .Select(c => c switch
            {
                'r' => Colors.Red,
                'o' => Colors.Orange,
                'y' => Colors.Yellow,
                'g' => Colors.Green,
                'b' => Colors.Blue,
                'v' => Colors.Violet,
                _ => throw new NotSupportedException()
            })
            .ToArray();
        return new Solution(commands);
    }
}