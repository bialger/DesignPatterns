using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class GroupAddressee : IAddressee
{
    private readonly IEnumerable<IAddressee> _addressees;

    public GroupAddressee(IEnumerable<IAddressee> addressees)
    {
        _addressees = addressees;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        MessageDeliveryResult result = new MessageDeliveryResult.Success();

        foreach (IAddressee addressee in _addressees)
        {
            MessageDeliveryResult deliveryResult = addressee.PassMessage(message);

            if (deliveryResult is not MessageDeliveryResult.Success)
            {
                result = deliveryResult;
            }
        }

        return result;
    }

    public class GroupAddresseeBuilder
    {
        private readonly List<IAddressee> _addressees = [];

        public GroupAddresseeBuilder AddAddressee(IAddressee addressee)
        {
            _addressees.Add(addressee);
            return this;
        }

        public GroupAddressee Build()
        {
            return new GroupAddressee(_addressees);
        }
    }
}
