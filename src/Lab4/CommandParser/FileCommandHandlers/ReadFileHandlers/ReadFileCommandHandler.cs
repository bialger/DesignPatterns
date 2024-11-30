using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.ReadFileHandlers;

public class ReadFileCommandHandler : CommandHandlerBase
{
    private readonly IReadFileDataCommandHandler _nextLevelHandler;

    public ReadFileCommandHandler(IReadFileDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "show")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new ReadFileCommand.ReadFileCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}