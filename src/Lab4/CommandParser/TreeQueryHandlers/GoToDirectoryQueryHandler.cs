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

    public override CommandParsingResult Handle(IEnumerator<string> arguments)
    {
        CommandParsingResult stoppedFailure = new CommandParsingResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        var commandBuilder = new GoToDirectoryCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandParsingResult.Failure(new NoParametersPassedWriter());
        }

        GoToDirectoryCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        GoToDirectoryCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.Path))
        {
            return new CommandParsingResult.Failure(new NoPathWriter());
        }

        return new CommandParsingResult.Success(new GoToDirectoryCommand(builder.Build()));
    }
}