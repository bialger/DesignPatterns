namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

public abstract record UserReadMessageResult
{
    private UserReadMessageResult() { }

    public record Success() : UserReadMessageResult;

    public record NoSuchMessageFailure() : UserReadMessageResult;

    public record AlreadyReadFailure() : UserReadMessageResult;
}
