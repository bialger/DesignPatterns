namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class Identifier : IEquatable<Identifier>
{
    public Identifier(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public Identifier Next()
    {
        return new Identifier(Value + 1);
    }

    public bool Equals(Identifier? other)
    {
        return other is not null && Value == other.Value;
    }

    public override string ToString()
    {
        return Value.ToString();
    }

    public override bool Equals(object? obj)
    {
        return obj is Identifier id && Equals(id);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
}