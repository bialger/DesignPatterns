using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.MoveFileHandlers;

public abstract class MoveFileDataCommandHandlerBase : IMoveFileDataCommandHandler
{
    protected IMoveFileDataCommandHandler? NextHandler { get; private set; }

    public IMoveFileDataCommandHandler AddNext(IMoveFileDataCommandHandler handler)
    {
        if (NextHandler is null)
        {
            NextHandler = handler;
        }
        else
        {
            NextHandler.AddNext(handler);
        }

        return this;
    }

    public abstract MoveFileCommand.MoveFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        MoveFileCommand.MoveFileCommandBuilder builder);
}