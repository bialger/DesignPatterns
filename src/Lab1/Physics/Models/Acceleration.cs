using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Acceleration
{
    private const double Tolerance = 1e-4;
    private const double SiUnitMultiplier = 1;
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

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append(_value);
        result.Append(" m/s^2");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        return obj is Acceleration other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    public bool Equals(Acceleration other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
