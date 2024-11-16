using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Loggers;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Addressees;

public class LoggingAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly ILogger _logger;

    public LoggingAddressee(IAddressee addressee, ILogger logger)
    {
        _addressee = addressee;
        _logger = logger;
    }

    public MessageDeliveryResult PassMessage(Message message)
    {
        _logger.Log($"Sending message: {message}");
        MessageDeliveryResult result = _addressee.PassMessage(message);
        _logger.Log(result is MessageDeliveryResult.Success ? "Message sent successfully." : "Failed to send message.");

        return result;
    }
}
