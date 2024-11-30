using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.GoToDirectoryHandlers;

public class GoToDirectoryCommandHandler : CommandHandlerBase
{
    private readonly IGoToDirectoryDataCommandHandler _nextLevelHandler;

    public GoToDirectoryCommandHandler(IGoToDirectoryDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "goto")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new GoToDirectoryCommand.GoToDirectoryCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}