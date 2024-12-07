using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers;

public class CreateDirectoryTreeQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "list";
    private readonly IQueryParametersHandler<CreateDirectoryTreeCommandParameters.Builder> _nextLevelParametersHandler;

    public CreateDirectoryTreeQueryHandler(
        IQueryParametersHandler<CreateDirectoryTreeCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new CreateDirectoryTreeCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Success(new CreateDirectoryTreeCommand(commandBuilder.Build()));
        }

        CreateDirectoryTreeCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        CreateDirectoryTreeCommandParameters parameters = builder.Build();

        if (parameters.Depth < 0)
        {
            return new CommandCreationResult.Failure(new IncorrectDepthWriter(parameters.Depth));
        }

        return new CommandCreationResult.Success(new CreateDirectoryTreeCommand(parameters));
    }
}