using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class DeleteFileQueryHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<UnaryCommandParameters.Builder> _nextLevelHandler;

    public DeleteFileQueryHandler(IDataCommandHandler<UnaryCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "delete")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new UnaryCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        UnaryCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new DeleteFileCommand(builder.Build());
    }
}