using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.MoveFileHandlers;

public class MoveFileCommandHandler : CommandHandlerBase
{
    private readonly IMoveFileDataCommandHandler _nextLevelHandler;

    public MoveFileCommandHandler(IMoveFileDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "move")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new MoveFileCommand.MoveFileCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}