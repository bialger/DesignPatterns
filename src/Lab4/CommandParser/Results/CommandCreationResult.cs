using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public abstract record CommandCreationResult
{
    private CommandCreationResult() { }

    public sealed record Success(ICommand Command) : CommandCreationResult;

    public sealed record Failure(ICommandCreationErrorWriter ErrorWriter) : CommandCreationResult;
}