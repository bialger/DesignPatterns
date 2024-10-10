using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Acceleration
{
    private const double Tolerance = 1e-4;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 0.0000771604938;
    private const double ImperialUnitMultiplier = 0.000124177778;
    private const double SgsUnitMultiplier = 0.01;
    private readonly double _value;

    public static Acceleration Zero => new(0);

    private Acceleration(double value)
    {
        _value = value;
    }

    public static Acceleration FromSiUnit(double value)
    {
        return new Acceleration(value * SiUnitMultiplier);
    }

    public static Acceleration FromKilometersTonsHours(double value)
    {
        return new Acceleration(value * KilometersTonsHoursMultiplier);
    }

    public static Acceleration FromImperialUnit(double value)
    {
        return new Acceleration(value * ImperialUnitMultiplier);
    }

    public static Acceleration FromSgsUnit(double value)
    {
        return new Acceleration(value * SgsUnitMultiplier);
    }

    public static Acceleration operator +(Acceleration left, Acceleration right)
    {
        return new Acceleration(left._value + right._value);
    }

    public static Acceleration operator -(Acceleration left, Acceleration right)
    {
        return new Acceleration(left._value - right._value);
    }

    public static bool operator >(Acceleration left, Acceleration right) => left._value > right._value;

    public static bool operator <(Acceleration left, Acceleration right) => left._value < right._value;

    public static bool operator ==(Acceleration left, Acceleration right) => left.Equals(right);

    public static bool operator !=(Acceleration left, Acceleration right) => !left.Equals(right);

    public Acceleration ScaleBy(double factor)
    {
        return new Acceleration(_value * factor);
    }

    public Velocity MultiplyBy(Time time)
    {
        return Velocity.FromSiUnit(ToSiUnit() * time.ToSiUnit());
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
        result.Append(" m/s^2");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Acceleration)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Acceleration other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
