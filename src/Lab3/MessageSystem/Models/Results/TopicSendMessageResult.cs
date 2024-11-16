namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

public abstract record TopicSendMessageResult
{
    private TopicSendMessageResult() { }

    public record Success() : TopicSendMessageResult;

    public record Failure() : TopicSendMessageResult;
}
