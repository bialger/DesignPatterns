using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public class ConnectCommandHandler : CommandHandlerBase
{
    private readonly IConnectDataCommandHandler _nextLevelHandler;

    public ConnectCommandHandler(IConnectDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "connect")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new ConnectCommand.ConnectCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}