using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class CopyFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "copy";
    private readonly IQueryParametersHandler<CopyFileCommandParameters.Builder> _nextLevelParametersHandler;

    public CopyFileQueryHandler(IQueryParametersHandler<CopyFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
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

        CopyFileCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new CopyFileCommand(builder.Build());
    }
}