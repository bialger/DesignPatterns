using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.CopyFileHandlers;

public abstract class CopyFileDataCommandHandlerBase : ICopyFileDataCommandHandler
{
    protected ICopyFileDataCommandHandler? NextHandler { get; private set; }

    public ICopyFileDataCommandHandler AddNext(ICopyFileDataCommandHandler handler)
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

    public abstract CopyFileCommand.CopyFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CopyFileCommand.CopyFileCommandBuilder builder);
}