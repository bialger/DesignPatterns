namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public class UnknownErrorWriter : IErrorWriter
{
    public UnknownErrorWriter(string message)
    {
        Message = message;
    }

    public string Message { get; }
}