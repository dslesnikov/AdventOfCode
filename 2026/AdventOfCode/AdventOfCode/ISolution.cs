namespace AdventOfCode;

public interface ISolution
{
    static abstract int Day { get; }
    
    string SolvePart1();

    string SolvePart2() => "Not Implemented Yet";
}