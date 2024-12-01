using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class MoveFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "move";
    private readonly IQueryParametersHandler<MoveFileCommandParameters.Builder> _nextLevelParametersHandler;

    public MoveFileQueryHandler(IQueryParametersHandler<MoveFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new MoveFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        MoveFileCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new MoveFileCommand(builder.Build());
    }
}