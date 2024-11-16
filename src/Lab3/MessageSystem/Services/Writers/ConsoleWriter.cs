namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;

public class ConsoleWriter : IWriter
{
    public void WriteLine(string line)
    {
        Console.WriteLine(line);
    }

    public void Clean()
    {
        Console.Clear();
    }
}
