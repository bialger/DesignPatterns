using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.DeleteFileHandlers;

public abstract class DeleteFileDataCommandHandlerBase : IDeleteFileDataCommandHandler
{
    protected IDeleteFileDataCommandHandler? NextHandler { get; private set; }

    public IDeleteFileDataCommandHandler AddNext(IDeleteFileDataCommandHandler handler)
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

    public abstract DeleteFileCommand.DeleteFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        DeleteFileCommand.DeleteFileCommandBuilder builder);
}