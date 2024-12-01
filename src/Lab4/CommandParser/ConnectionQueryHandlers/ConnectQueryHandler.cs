using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;

public class ConnectQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "connect";
    private readonly IQueryParametersHandler<ConnectCommandParameters.Builder> _nextLevelParametersHandler;

    public ConnectQueryHandler(IQueryParametersHandler<ConnectCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new ConnectCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        ConnectCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new ConnectCommand(builder.Build());
    }
}