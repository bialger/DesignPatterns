using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class EndpointAddressee : IAddressee
{
    private readonly IMessageEndpoint _endpoint;

    public EndpointAddressee(IMessageEndpoint endpoint)
    {
        _endpoint = endpoint;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        _endpoint.SendMessage(message.ToString());
        return new MessageDeliveryResult.Success();
    }
}
