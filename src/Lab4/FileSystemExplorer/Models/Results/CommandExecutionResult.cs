namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public abstract record CommandExecutionResult
{
    private CommandExecutionResult() { }

    public sealed record Success(string Result) : CommandExecutionResult;

    public sealed record Failure(IErrorWriter ErrorWriter) : CommandExecutionResult;
}
