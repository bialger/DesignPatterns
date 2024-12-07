using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers;

public class GoToDirectoryQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "goto";
    private readonly IQueryParametersHandler<GoToDirectoryCommandParameters.Builder> _nextLevelParametersHandler;

    public GoToDirectoryQueryHandler(IQueryParametersHandler<GoToDirectoryCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new GoToDirectoryCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        GoToDirectoryCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        GoToDirectoryCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.Path))
        {
            return new CommandCreationResult.Failure(new NoPathWriter());
        }

        return new CommandCreationResult.Success(new GoToDirectoryCommand(builder.Build()));
    }
}