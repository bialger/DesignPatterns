using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;

public class User : IMessageEndpoint
{
    private readonly Dictionary<string, MessageStatus> _messages;

    public User()
    {
        _messages = [];
    }

    public void SendMessage(string message)
    {
        if (_messages.ContainsKey(message)) return;

        _messages[message] = new MessageStatus();
    }

    public UserReadMessageResult ReadMessage(string message)
    {
        if (_messages.ContainsKey(message) is false)
        {
            return new UserReadMessageResult.NoSuchMessageFailure();
        }

        return _messages[message].TryMarkAsRead()
            ? new UserReadMessageResult.Success()
            : new UserReadMessageResult.AlreadyReadFailure();
    }

    public MessageCheckResult CheckMessage(string message)
    {
        if (_messages.ContainsKey(message) is false)
        {
            return new MessageCheckResult.NotContains();
        }

        return new MessageCheckResult.Contains(_messages[message].IsRead);
    }

    private class MessageStatus
    {
        public bool IsRead { get; private set; } = false;

        public bool TryMarkAsRead()
        {
            if (IsRead) return false;

            IsRead = true;
            return true;
        }
    }
}
