using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class MoveFileQueryHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<MoveFileCommandParameters.Builder> _nextLevelHandler;

    public MoveFileQueryHandler(IDataCommandHandler<MoveFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "move")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new MoveFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        MoveFileCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new MoveFileCommand(builder.Build());
    }
}