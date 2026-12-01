using AdventOfCode;
using AdventOfCode.Day1DustyShed;

var solution = Create<Solution>();

var part1 = solution.SolvePart1();
Console.WriteLine($"Part 1: {part1}");

var part2 = solution.SolvePart2();
Console.WriteLine($"Part 2: {part2}");

return;


static TSolution Create<TSolution>() where TSolution : IFromDayNumber<TSolution>, ISolution
{
    return TSolution.Create(TSolution.Day);
}