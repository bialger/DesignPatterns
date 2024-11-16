namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

public abstract record MessageDeliveryResult
{
    private MessageDeliveryResult() { }

    public record Success() : MessageDeliveryResult;

    public record Failure() : MessageDeliveryResult;
}
