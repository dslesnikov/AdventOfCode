namespace AdventOfCode.Day4PerilousPier;

public class Solution : ISolution, IFromLines<Barcode, Solution>
{
    public static int Day => 4;

    private readonly IReadOnlyList<Barcode> _barcodes;

    private Solution(IReadOnlyList<Barcode> barcodes)
    {
        _barcodes = barcodes;
    }

    public string SolvePart1()
    {
        var result = _barcodes.Sum(ShortestPrefix);
        return result.ToString();
    }

    public string SolvePart2()
    {
        var supercode = _barcodes.SelectMany(x => x.Colors).ToArray();
        var result = ShortestPrefix(new Barcode
        {
            Colors = supercode
        });
        return result.ToString();
    }

    private static int ShortestPrefix(Barcode code)
    {
        for (var length = 1; length <= code.Colors.Length; length++)
        {
            var match = true;
            outer: for (var i = 0; i < length; i++)
            {
                var color = code.Colors[i];
                for (var j = i + length; j < code.Colors.Length; j += length)
                {
                    if (color == Color.Unknown && code.Colors[j] != Color.Unknown)
                    {
                        color = code.Colors[j];
                    }

                    if (color != code.Colors[j] && code.Colors[j] != Color.Unknown)
                    {
                        match = false;
                        break outer;
                    }
                }
            }

            if (match)
            {
                return length;
            }
        }

        return code.Colors.Length;
    }

    public static Barcode ParseLine(string line)
    {
        return Barcode.Parse(line);
    }

    public static Solution Create(IReadOnlyList<Barcode> items)
    {
        return new Solution(items);
    }
}