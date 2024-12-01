using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class RenameFileQueryHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<RenameFileCommandParameters.Builder> _nextLevelHandler;

    public RenameFileQueryHandler(IDataCommandHandler<RenameFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "rename")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new RenameFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        RenameFileCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null)
        {
            return null;
        }

        return new RenameFileCommand(builder.Build());
    }
}