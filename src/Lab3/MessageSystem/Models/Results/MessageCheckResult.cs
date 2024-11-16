namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

public abstract record MessageCheckResult
{
    private MessageCheckResult() { }

    public record Contains(bool IsRead) : MessageCheckResult;

    public record NotContains() : MessageCheckResult;
}
