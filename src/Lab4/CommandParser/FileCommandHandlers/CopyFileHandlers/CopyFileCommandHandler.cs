using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.CopyFileHandlers;

public class CopyFileCommandHandler : CommandHandlerBase
{
    private readonly ICopyFileDataCommandHandler _nextLevelHandler;

    public CopyFileCommandHandler(ICopyFileDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "copy")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new CopyFileCommand.CopyFileCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}