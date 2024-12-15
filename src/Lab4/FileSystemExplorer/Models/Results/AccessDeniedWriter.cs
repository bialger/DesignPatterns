namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public class AccessDeniedWriter : IErrorWriter
{
    public AccessDeniedWriter(string path)
    {
        Message = $"Access to the path '{path}' is denied.";
    }

    public AccessDeniedWriter(string path, string secondPath)
    {
        Message = $"Access to the path '{path}' or '{secondPath}' is denied.";
    }

    public string Message { get; }
}
