namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public class IsFileWriter : IErrorWriter
{
    public IsFileWriter(string path)
    {
        Message = $"The path '{path}' is a file, expected a directory.";
    }

    public IsFileWriter(string path, string secondPath)
    {
        Message = $"The path '{path}' or '{secondPath}' is a file, expected a directory.";
    }

    public string Message { get; }
}
