using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Time
{
    private const double Tolerance = 1e-4;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 3600;
    private const double ImperialUnitMultiplier = 3600;
    private const double SgsUnitMultiplier = 1;
    private const double MinutesMultiplier = 60;
    private readonly double _value;

    public static Time Zero => new(0);

    private Time(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        _value = value;
    }

    public static Time FromSiUnit(double value)
    {
        return new Time(value * SiUnitMultiplier);
    }

    public static Time FromKilometersTonsHours(double value)
    {
        return new Time(value * KilometersTonsHoursMultiplier);
    }

    public static Time FromImperialUnit(double value)
    {
        return new Time(value * ImperialUnitMultiplier);
    }

    public static Time FromSgsUnit(double value)
    {
        return new Time(value * SgsUnitMultiplier);
    }

    public static Time FromMinutes(double value)
    {
        return new Time(value * MinutesMultiplier);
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
        return _value / SiUnitMultiplier;
    }

    public double ToKilometersTonsHours()
    {
        return _value / KilometersTonsHoursMultiplier;
    }

    public double ToImperialUnit()
    {
        return _value / ImperialUnitMultiplier;
    }

    public double ToSgsUnit()
    {
        return _value / SgsUnitMultiplier;
    }

    public double ToMinutes()
    {
        return _value / MinutesMultiplier;
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append(_value);
        result.Append(" s");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Time)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Time other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
