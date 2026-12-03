namespace AdventOfCode;

public interface IFromLines<TItem, out TSolution> : IFromDayNumber<TSolution>
    where TSolution : ISolution, IFromLines<TItem, TSolution>
{
    static abstract TItem ParseLine(string line);
    
    static abstract TSolution Create(IReadOnlyList<TItem> items);

    static TSolution IFromDayNumber<TSolution>.Create(int dayNumber)
    {
        var lines = File.ReadAllLines($"input/{dayNumber:00}.txt");
        var items = lines.Select(TSolution.ParseLine).ToArray();
        return TSolution.Create(items);
    }
}

public interface IFromText<out TSolution> : IFromDayNumber<TSolution>
    where TSolution : ISolution, IFromText<TSolution>
{
    static abstract TSolution Create(string input);

    static TSolution IFromDayNumber<TSolution>.Create(int dayNumber)
    {
        var text = File.ReadAllText($"input/{dayNumber:00}.txt");
        return TSolution.Create(text);
    }
}