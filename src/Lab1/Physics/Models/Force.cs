using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

public class Force
{
    private const double Tolerance = 1e-4;
    private const double SiUnitMultiplier = 1;
    private const double KilometersTonsHoursMultiplier = 0.07716049383;
    private const double ImperialUnitMultiplier = 0.00005632604;
    private const double SgsUnitMultiplier = 0.00001;
    private readonly double _value;

    public static Force Zero => new Force(0);

    private Force(double value)
    {
        _value = value;
    }

    public static Force FromSiUnit(double value)
    {
        return new Force(value * SiUnitMultiplier);
    }

    public static Force FromKilometersTonsHours(double value)
    {
        return new Force(value * KilometersTonsHoursMultiplier);
    }

    public static Force FromImperialUnit(double value)
    {
        return new Force(value * ImperialUnitMultiplier);
    }

    public static Force FromSgsUnit(double value)
    {
        return new Force(value * SgsUnitMultiplier);
    }

    public static Force operator +(Force a, Force b)
    {
        return new Force(a._value + b._value);
    }

    public static Force operator -(Force a, Force b)
    {
        return new Force(a._value - b._value);
    }

    public static bool operator >(Force a, Force b) => a._value > b._value;

    public static bool operator <(Force a, Force b) => a._value < b._value;

    public static bool operator ==(Force a, Force b) => a.Equals(b);

    public static bool operator !=(Force a, Force b) => !a.Equals(b);

    public Force ScaleBy(double factor)
    {
        return new Force(_value * factor);
    }

    public Acceleration DivideBy(Mass mass)
    {
        return Acceleration.FromSiUnit(ToSiUnit() / mass.ToSiUnit());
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
        result.Append(" N");
        return result.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Force)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    private bool Equals(Force other)
    {
        return Math.Abs(_value - other._value) < Tolerance;
    }
}
