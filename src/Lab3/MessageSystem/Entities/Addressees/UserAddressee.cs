using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class UserAddressee : IAddressee
{
    private readonly User _user;

    public UserAddressee(User user)
    {
        _user = user;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        _user.SendMessage(message.ToString());
        return new MessageDeliveryResult.Success();
    }
}