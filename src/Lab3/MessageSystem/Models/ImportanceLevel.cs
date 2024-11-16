namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;

public class ImportanceLevel
{
    public ImportanceLevel(int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        Level = level;
    }

    public int Level { get; }
}
