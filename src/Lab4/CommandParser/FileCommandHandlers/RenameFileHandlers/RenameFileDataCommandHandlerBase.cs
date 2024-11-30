using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.RenameFileHandlers;

public abstract class RenameFileDataCommandHandlerBase : IRenameFileDataCommandHandler
{
    protected IRenameFileDataCommandHandler? NextHandler { get; private set; }

    public IRenameFileDataCommandHandler AddNext(IRenameFileDataCommandHandler handler)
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

    public abstract RenameFileCommand.RenameFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommand.RenameFileCommandBuilder builder);
}