using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.DeleteFileHandlers;

public class DeleteFileCommandHandler : CommandHandlerBase
{
    private readonly IDeleteFileDataCommandHandler _nextLevelHandler;

    public DeleteFileCommandHandler(IDeleteFileDataCommandHandler nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "delete")
        {
            return NextHandler?.Handle(arguments);
        }

        var commandBuilder = new DeleteFileCommand.DeleteFileCommandBuilder();

        if (!arguments.MoveNext())
        {
            return null;
        }

        return _nextLevelHandler.Handle(arguments, commandBuilder);
    }
}