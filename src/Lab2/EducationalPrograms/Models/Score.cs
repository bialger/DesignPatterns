namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class Score : IEquatable<Score>
{
    public Score(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxValue);
        Value = value;
    }

    public static int MaxValue => 100;

    public int Value { get; }

    public bool Equals(Score? other)
    {
        return other is not null && Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Score point && Equals(point);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}
