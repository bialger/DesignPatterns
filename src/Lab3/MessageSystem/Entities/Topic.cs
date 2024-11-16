using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities;

public class Topic
{
    private readonly IEnumerable<IAddressee> _addressees;

    private Topic(IEnumerable<IAddressee> addressees, string name)
    {
        _addressees = addressees;
        Name = name;
    }

    public string Name { get; }

    public TopicSendMessageResult PassMessage(Message message)
    {
        TopicSendMessageResult result = new TopicSendMessageResult.Success();

        foreach (IAddressee addressee in _addressees)
        {
            if (addressee.PassMessage(message) is not MessageDeliveryResult.Success)
            {
                result = new TopicSendMessageResult.Failure();
            }
        }

        return result;
    }

    public class TopicBuilder
    {
        private readonly List<IAddressee> _addressees = new();
        private string _name = string.Empty;

        public TopicBuilder AddAddressee(IAddressee addressee)
        {
            _addressees.Add(addressee);
            return this;
        }

        public TopicBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public Topic Build()
        {
            return new Topic(_addressees, _name);
        }
    }
}