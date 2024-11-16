namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;

public record Message(string Header, string Body, ImportanceLevel ImportanceLevel) : IEquatable<Message>
{
    public override string ToString()
    {
        return $"{Header}\n\n{Body}";
    }
}
