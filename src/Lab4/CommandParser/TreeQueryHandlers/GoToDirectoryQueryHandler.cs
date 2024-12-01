using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers;

public class GoToDirectoryQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "goto";
    private readonly IDataQueryHandler<GoToDirectoryCommandParameters.Builder> _nextLevelHandler;

    public GoToDirectoryQueryHandler(IDataQueryHandler<GoToDirectoryCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new GoToDirectoryCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        GoToDirectoryCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new GoToDirectoryCommand(builder.Build());
    }
}