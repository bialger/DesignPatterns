using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class DeleteFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "delete";
    private readonly IDataQueryHandler<DeleteFileCommandParameters.Builder> _nextLevelHandler;

    public DeleteFileQueryHandler(IDataQueryHandler<DeleteFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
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

        DeleteFileCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new DeleteFileCommand(builder.Build());
    }
}