using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers;

public class TreeCommandHandler : CommandHandlerBase
{
    private readonly ICommandHandler _nextLevelHandler;

    public TreeCommandHandler(ICommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "tree")
        {
            return NextHandler?.Handle(arguments);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments);
    }
}