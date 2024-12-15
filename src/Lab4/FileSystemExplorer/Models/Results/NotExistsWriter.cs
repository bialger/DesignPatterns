namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public class NotExistsWriter : IErrorWriter
{
    public NotExistsWriter(string path)
    {
        Message = $"The path '{path}' does not exist.";
    }

    public NotExistsWriter(string path, string secondPath)
    {
        Message = $"The path '{path}' or '{secondPath}' does not exist.";
    }

    public string Message { get; }
}
