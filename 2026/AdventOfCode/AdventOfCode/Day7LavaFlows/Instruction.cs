using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace AdventOfCode.Day7LavaFlows;

public partial record Position(string Label, int Y, int X)
{
    public static bool TryParse(string line, [NotNullWhen(true)] out Position? position)
    {
        position = null;
        var match = Format.Match(line);
        if (!match.Success)
        {
            return false;
        }
        var label = match.Groups["Label"].Value;
        var x = int.Parse(match.Groups["X"].Value);
        var y = int.Parse(match.Groups["Y"].Value);
        position = new Position(label, y, x);
        return true;
    }
    
    [GeneratedRegex(@"(?<Label>[A-Z]+) is at (?<Y>\d+),(?<X>\d+)")]
    private static partial Regex Format { get; }
}

public partial record Relative(string Label, string From, int DeltaY, int DeltaX)
{
    public static bool TryParse(string line, [NotNullWhen(true)] out Relative? position)
    {
        position = null;
        var match = Format.Match(line);
        if (!match.Success)
        {
            return false;
        }
        var label = match.Groups["Label"].Value;
        var from = match.Groups["From"].Value;
        var deltaY = int.Parse(match.Groups["DeltaY"].Value.Replace("+", string.Empty));
        var deltaX = int.Parse(match.Groups["DeltaX"].Value.Replace("+", string.Empty));
        position = new Relative(label, from, deltaY, deltaX);
        return true;
    }
    
    [GeneratedRegex(@"(?<Label>[A-Z]+) is (?<DeltaY>[-+]\d+),(?<DeltaX>[-+]\d+) from (?<From>[A-Z]+)")]
    private static partial Regex Format { get; }
}

public partial record Between(string Label, string First, string Second)
{
    public static bool TryParse(string line, [NotNullWhen(true)] out Between? position)
    {
        position = null;
        var match = Format.Match(line);
        if (!match.Success)
        {
            return false;
        }
        var label = match.Groups["Label"].Value;
        var first = match.Groups["First"].Value;
        var second = match.Groups["Second"].Value;
        position = new Between(label, first, second);
        return true;
    }
    
    [GeneratedRegex("(?<Label>[A-Z]+) is between (?<First>[A-Z]+) and (?<Second>[A-Z]+)")]
    private static partial Regex Format { get; }
}

public union Instruction(Position, Relative, Between)
{
    public static Instruction Parse(string line)
    {
        if (Position.TryParse(line, out var position))
        {
            return position;
        }

        if (Relative.TryParse(line, out var relative))
        {
            return relative;
        }

        if (Between.TryParse(line, out var between))
        {
            return between;
        }
        
        throw new NotSupportedException($"Cannot parse {line}");
    }
}