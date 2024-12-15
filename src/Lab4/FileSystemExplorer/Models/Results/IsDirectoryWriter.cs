namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public class IsDirectoryWriter : IErrorWriter
{
    public IsDirectoryWriter(string path)
    {
        Message = $"The path '{path}' is a directory, expected a file.";
    }

    public IsDirectoryWriter(string path, string secondPath)
    {
        Message = $"The path '{path}' or '{secondPath}' is a directory, expected a file.";
    }

    public string Message { get; }
}
