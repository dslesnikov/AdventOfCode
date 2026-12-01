namespace AdventOfCode;

public interface IFromDayNumber<out TSolution>
{
    static abstract TSolution Create(int dayNumber);
}