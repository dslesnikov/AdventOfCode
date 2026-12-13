namespace AdventOfCode.Day5RhythmicFactory;

public record Append(int Value);

public record Multiply(int Value);

public record Divide(int Value);

public record Replace(char From, char To);

public record Octate
{
    public int ApplyCapped(int value)
    {
        var result = int.Parse(Convert.ToString(value, 8));
        return result > 9999 ? value : result;
    }
}

public record Backspace;

public union Button(Append, Multiply, Divide, Replace, Octate, Backspace)
{
    public int Apply(int value)
    {
        return this switch
        {
            Append a => value * 10 + a.Value,
            Backspace => value / 10,
            Divide d => value / d.Value,
            Multiply m => value * m.Value,
            Octate => int.Parse(Convert.ToString(value, 8)),
            Replace r => int.Parse(value.ToString().Replace(r.From, r.To)),
        };
    }
    public int ApplyCapped(int value)
    {
        return this switch
        {
            Append a => value < 1000 ? value * 10 + a.Value : value,
            Backspace => value / 10,
            Divide d => value / d.Value,
            Multiply m => value * m.Value > 9999 ? value : value * m.Value,
            Octate o => o.ApplyCapped(value),
            Replace r => int.Parse(value.ToString().Replace(r.From, r.To)),
        };
    }
    
    public static Button Parse(string input)
    {
        if (input[1] == 'o')
        {
            return new Octate();
        }

        if (input[1] == 'b')
        {
            return new Backspace();
        }

        if (input[1] == '*')
        {
            return new Multiply(input[2] - '0');
        }

        if (input[1] == '/')
        {
            return new Divide(input[2] - '0');
        }

        if (input[2] == '-')
        {
            return new Replace(input[1], input[4]);
        }
        
        return new Append(input[1] - '0');
    }
}