using Microsoft.Z3;

namespace AdventOfCode.Day7LavaFlows;

public class Solution : ISolution, IFromLines<Instruction, Solution>
{
    public static int Day => 7;

    private readonly IReadOnlyList<Instruction> _instructions;
    private (Model,  Dictionary<string, (string Label, RealExpr X, RealExpr Y)>)? _calculated;

    private Solution(IReadOnlyList<Instruction> instructions)
    {
        _instructions = instructions;
    }

    public string SolvePart1()
    {
        return CalculateCoordinates("SHOVEL");
    }

    public string SolvePart2()
    {
        return CalculateCoordinates("X");
    }

    private string CalculateCoordinates(string target)
    {
        var (model, consts) = _calculated ??= CreateModel();
        var targetX = model.Eval(consts[target].X);
        var targetY = model.Eval(consts[target].Y);
        var targetXValue = (targetX as RatNum)!.Double;
        var targetYValue = (targetY as RatNum)!.Double;
        
        return $"{targetYValue},{targetXValue}";
    }

    private (Model, Dictionary<string, (string Label, RealExpr X, RealExpr Y)>) CreateModel()
    {
        var context = new Context();
        var solver = context.MkSolver();
        var consts = _instructions
            .SelectMany(x => (IReadOnlyList<string>)(x switch
            {
                Position p => [p.Label],
                Relative rel => [rel.Label, rel.From],
                Between bet => [bet.Label, bet.First, bet.Second]
            }))
            .Distinct()
            .Select(label =>
            {
                var xConst = context.MkRealConst($"{label}_X");
                var yConst = context.MkRealConst($"{label}_Y");
                return (Label: label, X: xConst, Y: yConst);
            })
            .ToDictionary(x => x.Label);
        foreach (var instruction in _instructions)
        {
            switch (instruction)
            {
                case Between between:
                {
                    var labelX = consts[between.Label].X;
                    var labelY = consts[between.Label].Y;
                    var firstX = consts[between.First].X;
                    var firstY = consts[between.First].Y;
                    var secondX = consts[between.Second].X;
                    var secondY = consts[between.Second].Y;
                    solver.Assert(context.MkEq(labelX, context.MkDiv(context.MkAdd(firstX, secondX), context.MkInt(2))));
                    solver.Assert(context.MkEq(labelY, context.MkDiv(context.MkAdd(firstY, secondY), context.MkInt(2))));
                    break;
                }
                case Position p:
                {
                    var labelX = consts[p.Label].X;
                    var labelY = consts[p.Label].Y;
                    var xValue = context.MkInt(p.X);
                    var yValue = context.MkInt(p.Y);
                    solver.Assert(context.MkEq(labelX, xValue));
                    solver.Assert(context.MkEq(labelY, yValue));
                    break;
                }
                case Relative relative:
                {
                    var labelX = consts[relative.Label].X;
                    var labelY = consts[relative.Label].Y;
                    var fromX = consts[relative.From].X;
                    var fromY = consts[relative.From].Y;
                    solver.Assert(context.MkEq(labelX, context.MkAdd(fromX, context.MkInt(relative.DeltaX))));
                    solver.Assert(context.MkEq(labelY, context.MkAdd(fromY, context.MkInt(relative.DeltaY))));
                    break;
                }
            }
        }

        var check = solver.Check();
        if (check != Status.SATISFIABLE)
        {
            throw new Exception($"SATISFIABLE: {check}");
        }
        return (solver.Model, consts);
    }

    public static Instruction ParseLine(string line)
    {
        return Instruction.Parse(line);
    }

    public static Solution Create(IReadOnlyList<Instruction> items)
    {
        return new Solution(items);
    }
}