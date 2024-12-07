using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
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

    public override CommandCreationResult Handle(IEnumerator<string> arguments)
    {
        CommandCreationResult stoppedFailure = new CommandCreationResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        var commandBuilder = new ConnectCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        ConnectCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        ConnectCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.Path))
        {
            return new CommandCreationResult.Failure(new NoPathWriter());
        }

        if (parameters.FileSystemFactory is null)
        {
            return new CommandCreationResult.Failure(new IncorrectConnectionModeWriter());
        }

        return new CommandCreationResult.Success(new ConnectCommand(parameters));
    }
}