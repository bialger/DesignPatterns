namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Loggers;

public class SimpleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"LOG: {message}");
    }
}
