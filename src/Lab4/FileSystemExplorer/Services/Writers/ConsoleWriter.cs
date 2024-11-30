namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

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
