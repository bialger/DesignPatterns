using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class FilteringAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly ImportanceLevel _minLevel;

    public FilteringAddressee(IAddressee addressee, ImportanceLevel minLevel)
    {
        _addressee = addressee;
        _minLevel = minLevel;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        if (message.ImportanceLevel.Level >= _minLevel.Level)
        {
            return _addressee.PassMessage(message);
        }

        return new MessageDeliveryResult.Failure();
    }
}
