using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class DisplayAddressee : IAddressee
{
    private readonly Display _user;

    public DisplayAddressee(Display user)
    {
        _user = user;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        _user.SendMessage(message.ToString());
        return new MessageDeliveryResult.Success();
    }
}