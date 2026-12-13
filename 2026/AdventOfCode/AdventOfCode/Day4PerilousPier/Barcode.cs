namespace AdventOfCode.Day4PerilousPier;

public readonly record struct Barcode
{
    public required Color[] Colors { get; init; }

    public static Barcode Parse(string line)
    {
        return new Barcode
        {
            Colors =
            [
                .. line.Select(c => c switch
                {
                    'r' => Color.Red,
                    'o' => Color.Orange,
                    'y' => Color.Yellow,
                    'g' => Color.Green,
                    'b' => Color.Blue,
                    'v' => Color.Violet,
                    _ => Color.Unknown
                })
            ]
        };
    }
}