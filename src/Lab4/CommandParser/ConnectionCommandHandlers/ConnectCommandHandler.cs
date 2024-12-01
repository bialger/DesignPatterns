using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public class ConnectCommandHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<ConnectCommandParameters.Builder> _nextLevelHandler;

    public ConnectCommandHandler(IDataCommandHandler<ConnectCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "connect")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new ConnectCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        ConnectCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new ConnectCommand(builder.Build());
    }
}