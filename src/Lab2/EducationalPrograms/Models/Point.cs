namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class Point : IEquatable<Point>
{
    public Point(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxValue);
        Value = value;
    }

    public int MaxValue { get; } = 100;

    public int Value { get; }

    public bool Equals(Point? other)
    {
        return other is not null && Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Point point && Equals(point);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}
