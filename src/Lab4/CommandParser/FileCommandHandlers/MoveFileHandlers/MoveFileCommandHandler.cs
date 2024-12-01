using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.MoveFileHandlers;

public class MoveFileCommandHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<BinaryCommandParameters.Builder> _nextLevelHandler;

    public MoveFileCommandHandler(IDataCommandHandler<BinaryCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "move")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new BinaryCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        BinaryCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new MoveFileCommand(builder.Build());
    }
}