using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class RenameFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "rename";
    private readonly IQueryParametersHandler<RenameFileCommandParameters.Builder> _nextLevelParametersHandler;

    public RenameFileQueryHandler(IQueryParametersHandler<RenameFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new RenameFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        RenameFileCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new RenameFileCommand(builder.Build());
    }
}