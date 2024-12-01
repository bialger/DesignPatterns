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

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new CreateDirectoryTreeCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CreateDirectoryTreeCommand(commandBuilder.Build());
        }

        CreateDirectoryTreeCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null) return null;

        return new CreateDirectoryTreeCommand(builder.Build());
    }
}