using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class DeleteFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "delete";
    private readonly IQueryParametersHandler<DeleteFileCommandParameters.Builder> _nextLevelParametersHandler;

    public DeleteFileQueryHandler(IQueryParametersHandler<DeleteFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new DeleteFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        DeleteFileCommandParameters.Builder? builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new DeleteFileCommand(builder.Build());
    }
}