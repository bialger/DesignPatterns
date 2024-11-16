using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;

public class User : IMessageEndpoint
{
    private readonly List<MessageAndStatus> _messages;

    public User()
    {
        _messages = [];
    }

    public IEnumerable<string> Messages => _messages.Select(item => item.Message);

    public void SendMessage(string message)
    {
        _messages.Add(new MessageAndStatus(message));
    }

    public UserReadMessageResult ReadMessage(string message)
    {
        return _messages
            .Where(item => item.Message == message)
            .Select<MessageAndStatus, UserReadMessageResult>(item =>
                item.TryMarkAsRead()
                    ? new UserReadMessageResult.Success()
                    : new UserReadMessageResult.AlreadyReadFailure())
            .DefaultIfEmpty(new UserReadMessageResult.NoSuchMessageFailure())
            .First();
    }

    public MessageCheckResult CheckMessage(string message)
    {
        return _messages
            .Where(item => item.Message == message)
            .Select(item => new MessageCheckResult.Contains(item.IsRead))
            .DefaultIfEmpty<MessageCheckResult>(new MessageCheckResult.NotContains())
            .First();
    }

    private class MessageAndStatus : IEquatable<MessageAndStatus>
    {
        public MessageAndStatus(string message)
        {
            Message = message;
            IsRead = false;
        }

        public string Message { get; }

        public bool IsRead { get; private set; }

        public bool TryMarkAsRead()
        {
            if (IsRead) return false;

            IsRead = true;
            return true;
        }

        public bool Equals(MessageAndStatus? other)
        {
            return other is not null && Message == other.Message;
        }

        public override bool Equals(object? obj)
        {
            return obj is MessageAndStatus other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Message.GetHashCode(StringComparison.Ordinal);
        }
    }
}