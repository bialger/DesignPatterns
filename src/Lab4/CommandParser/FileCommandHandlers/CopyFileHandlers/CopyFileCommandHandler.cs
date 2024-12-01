using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.CopyFileHandlers;

public class CopyFileCommandHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<BinaryCommandParameters.Builder> _nextLevelHandler;

    public CopyFileCommandHandler(IDataCommandHandler<BinaryCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "copy")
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

        return new CopyFileCommand(builder.Build());
    }
}