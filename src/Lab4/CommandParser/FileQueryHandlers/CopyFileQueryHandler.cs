using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class CopyFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "copy";
    private readonly IDataQueryHandler<CopyFileCommandParameters.Builder> _nextLevelHandler;

    public CopyFileQueryHandler(IDataQueryHandler<CopyFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new CopyFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        CopyFileCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new CopyFileCommand(builder.Build());
    }
}