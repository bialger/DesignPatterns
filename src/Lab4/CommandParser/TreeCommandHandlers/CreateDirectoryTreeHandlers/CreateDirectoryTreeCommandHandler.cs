using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.CreateDirectoryTreeHandlers;

public class CreateDirectoryTreeCommandHandler : CommandHandlerBase
{
    private readonly ICreateDirectoryTreeDataCommandHandler _nextLevelHandler;

    public CreateDirectoryTreeCommandHandler(ICreateDirectoryTreeDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        var commandBuilder = new CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}