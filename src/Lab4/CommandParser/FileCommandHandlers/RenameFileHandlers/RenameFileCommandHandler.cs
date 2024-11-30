using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.RenameFileHandlers;

public class RenameFileCommandHandler : CommandHandlerBase
{
    private readonly IRenameFileDataCommandHandler _nextLevelHandler;

    public RenameFileCommandHandler(IRenameFileDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "rename")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new RenameFileCommand.RenameFileCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}