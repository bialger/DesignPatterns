namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Time
{
    private const double Tolerance = 1e-4;
    private readonly TimeSpan _value;

    public Time(TimeSpan value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value.Ticks);
        _value = value;
    }

    public static Time Zero => new(TimeSpan.Zero);

    public static Time FromSiUnit(double value)
    {
        return new Time(TimeSpan.FromSeconds(value));
    }

    public static Time FromKilometersTonsHours(double value)
    {
        return new Time(TimeSpan.FromHours(value));
    }

    public static Time FromMinutes(double value)
    {
        return new Time(TimeSpan.FromMinutes(value));
    }

    public static Time operator +(Time left, Time right)
    {
        return new Time(left._value + right._value);
    }

    public static Time operator -(Time left, Time right)
    {
        return new Time(left._value - right._value);
    }

    public static bool operator >(Time left, Time right) => left._value > right._value;

    public static bool operator <(Time left, Time right) => left._value < right._value;

    public static bool operator ==(Time left, Time right) => left.Equals(right);

    public static bool operator !=(Time left, Time right) => !left.Equals(right);

    public Time ScaleBy(double factor)
    {
        return new Time(_value * factor);
    }

    public double ToSiUnit()
    {
        return _value.TotalSeconds;
    }

    public double ToKilometersTonsHours()
    {
        return _value.TotalHours;
    }

    public double ToMinutes()
    {
        return _value.TotalMinutes;
    }

    public override string ToString()
    {
        return _value.ToString();
    }

    public override bool Equals(object? obj)
    {
        return obj is Time other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    public bool Equals(Time other)
    {
        return Math.Abs(_value.TotalSeconds - other._value.TotalSeconds) < Tolerance;
    }
}
