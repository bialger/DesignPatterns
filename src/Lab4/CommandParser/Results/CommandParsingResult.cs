using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public abstract record CommandParsingResult
{
    private CommandParsingResult() { }

    public sealed record Success(ICommand Command) : CommandParsingResult;

    public sealed record Failure(ICommandCreationErrorWriter ErrorWriter) : CommandParsingResult;
}