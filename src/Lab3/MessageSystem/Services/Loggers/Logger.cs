using Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Loggers;

public class Logger : ILogger
{
    private readonly IWriter _writer;

    public Logger(IWriter writer)
    {
        _writer = writer;
    }

    public void Log(string message)
    {
        _writer.WriteLine($"LOG: {message}");
    }
}
