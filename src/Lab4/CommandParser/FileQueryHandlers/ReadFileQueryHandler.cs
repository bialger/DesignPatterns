using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class ReadFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "show";
    private readonly IDataQueryHandler<ReadFileCommandParameters.Builder> _nextLevelHandler;

    public ReadFileQueryHandler(IDataQueryHandler<ReadFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new ReadFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        ReadFileCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new ReadFileCommand(builder.Build());
    }
}