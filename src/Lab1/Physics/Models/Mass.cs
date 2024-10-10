using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Mass
{
    private const double Tolerance = 1e-4;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 1000;
    private const double ImperialUnitMultiplier = 0.453592;
    private const double SgsUnitMultiplier = 0.001;
    private readonly double _value;

    public static Mass Zero => new(0);

    private Mass(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        _value = value;
    }

    public static Mass FromSiUnit(double value)
    {
        return new Mass(value * SiUnitMultiplier);
    }

    public static Mass FromKilometersTonsHours(double value)
    {
        return new Mass(value * KilometersTonsHoursMultiplier);
    }

    public static Mass FromImperialUnit(double value)
    {
        return new Mass(value * ImperialUnitMultiplier);
    }

    public static Mass FromSgsUnit(double value)
    {
        return new Mass(value * SgsUnitMultiplier);
    }

    public static Mass operator +(Mass left, Mass right)
    {
        return new Mass(left._value + right._value);
    }

    public static Mass operator -(Mass left, Mass right)
    {
        return new Mass(left._value - right._value);
    }

    public static bool operator >(Mass left, Mass right) => left._value > right._value;

    public static bool operator <(Mass left, Mass right) => left._value < right._value;

    public static bool operator ==(Mass left, Mass right) => left.Equals(right);

    public static bool operator !=(Mass left, Mass right) => !left.Equals(right);

    public Mass ScaleBy(double factor)
    {
        return new Mass(_value * factor);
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

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append(_value);
        result.Append(" kg");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Mass)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Mass other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
