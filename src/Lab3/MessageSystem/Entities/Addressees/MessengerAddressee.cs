using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class MessengerAddressee : IAddressee
{
    private readonly Messenger _user;

    public MessengerAddressee(Messenger user)
    {
        _user = user;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        _user.SendMessage(message.ToString());
        return new MessageDeliveryResult.Success();
    }
}