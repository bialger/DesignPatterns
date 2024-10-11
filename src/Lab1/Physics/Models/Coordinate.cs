using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Coordinate
{
    private const double Tolerance = 1e-12;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 1000;
    private const double ImperialUnitMultiplier = 1609.344;
    private const double SgsUnitMultiplier = 0.01;
    private readonly double _value;

    public static Coordinate Zero => new(0);

    private Coordinate(double value)
    {
        _value = value;
    }

    public static Coordinate FromSiUnit(double value)
    {
        return new Coordinate(value * SiUnitMultiplier);
    }

    public static Coordinate FromKilometersTonsHours(double value)
    {
        return new Coordinate(value * KilometersTonsHoursMultiplier);
    }

    public static Coordinate FromImperialUnit(double value)
    {
        return new Coordinate(value * ImperialUnitMultiplier);
    }

    public static Coordinate FromSgsUnit(double value)
    {
        return new Coordinate(value * SgsUnitMultiplier);
    }

    public static Coordinate operator +(Coordinate left, Coordinate right)
    {
        return new Coordinate(left._value + right._value);
    }

    public static Coordinate operator -(Coordinate left, Coordinate right)
    {
        return new Coordinate(left._value - right._value);
    }

    public static bool operator >(Coordinate left, Coordinate right) => left._value > right._value;

    public static bool operator <(Coordinate left, Coordinate right) => left._value < right._value;

    public static bool operator ==(Coordinate left, Coordinate right) => left.Equals(right);

    public static bool operator !=(Coordinate left, Coordinate right) => !left.Equals(right);

    public Coordinate ScaleBy(double factor)
    {
        return new Coordinate(_value * factor);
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
        result.Append(" m");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Coordinate)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Coordinate other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
