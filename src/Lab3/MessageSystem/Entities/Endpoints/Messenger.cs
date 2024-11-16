using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Entities.Endpoints;

public class Messenger : IMessageEndpoint
{
    private readonly IWriter _writer;

    public Messenger(IWriter writer)
    {
        _writer = writer;
    }

    public void SendMessage(string message)
    {
        _writer.WriteLine($"Messenger: {message}");
    }
}
