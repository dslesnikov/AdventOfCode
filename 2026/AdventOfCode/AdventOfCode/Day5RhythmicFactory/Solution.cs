namespace AdventOfCode.Day5RhythmicFactory;

public class Solution : ISolution, IFromText<Solution>
{
    public static int Day => 5;

    private readonly IReadOnlyList<Button> _buttons;

    private Solution(IReadOnlyList<Button> buttons)
    {
        _buttons = buttons;
    }

    public string SolvePart1()
    {
        const int maxLength = 3;
        var initial = 0;
        var observed = new HashSet<int> { initial };
        var queue = new Queue<(int Current, int Length)>();
        queue.Enqueue((initial, 0));
        while (queue.TryDequeue(out var current))
        {
            foreach (var button in _buttons)
            {
                var value = button.Apply(current.Current);
                if (observed.Add(value) && current.Length + 1 < maxLength)
                {
                    queue.Enqueue((value, current.Length + 1));
                }
            }
        }

        return observed.Sum().ToString();
    }

    public string SolvePart2()
    {
        var initial = 0;
        var observed = new HashSet<int> { initial };
        var queue = new Queue<(int Current, int Length)>();
        queue.Enqueue((initial, 0));
        while (queue.TryDequeue(out var current))
        {
            foreach (var button in _buttons)
            {
                var value = button.ApplyCapped(current.Current);
                if (observed.Add(value))
                {
                    queue.Enqueue((value, current.Length + 1));
                }
            }
        }

        return observed.Sum().ToString();
    }

    public static Solution Create(string input)
    {
        var buttons = input.Split(' ').Select(Button.Parse).ToArray();
        return new Solution(buttons);
    }
}