using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Velocity
{
    private const double Tolerance = 1e-8;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 0.2777777778;
    private const double ImperialUnitMultiplier = 0.44704;
    private const double SgsUnitMultiplier = 0.01;
    private readonly double _value;

    public static Velocity Zero => new(0);

    private Velocity(double value)
    {
        _value = value;
    }

    public static Velocity FromSiUnit(double value)
    {
        return new Velocity(value * SiUnitMultiplier);
    }

    public static Velocity FromKilometersTonsHours(double value)
    {
        return new Velocity(value * KilometersTonsHoursMultiplier);
    }

    public static Velocity FromImperialUnit(double value)
    {
        return new Velocity(value * ImperialUnitMultiplier);
    }

    public static Velocity FromSgsUnit(double value)
    {
        return new Velocity(value * SgsUnitMultiplier);
    }

    public static Velocity operator +(Velocity left, Velocity right)
    {
        return new Velocity(left._value + right._value);
    }

    public static Velocity operator -(Velocity left, Velocity right)
    {
        return new Velocity(left._value - right._value);
    }

    public static bool operator >(Velocity left, Velocity right) => left._value > right._value;

    public static bool operator <(Velocity left, Velocity right) => left._value < right._value;

    public static bool operator ==(Velocity left, Velocity right) => left.Equals(right);

    public static bool operator !=(Velocity left, Velocity right) => !left.Equals(right);

    public Velocity ScaleBy(double factor)
    {
        return new Velocity(_value * factor);
    }

    public Coordinate MultiplyBy(Time time)
    {
        return Coordinate.FromSiUnit(ToSiUnit() * time.ToSiUnit());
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
        result.Append(" m/s");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Velocity)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Velocity other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
