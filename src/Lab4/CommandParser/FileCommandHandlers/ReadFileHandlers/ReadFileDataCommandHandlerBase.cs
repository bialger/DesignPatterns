using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.ReadFileHandlers;

public abstract class ReadFileDataCommandHandlerBase : IReadFileDataCommandHandler
{
    protected IReadFileDataCommandHandler? NextHandler { get; private set; }

    public IReadFileDataCommandHandler AddNext(IReadFileDataCommandHandler handler)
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

    public abstract ReadFileCommand.ReadFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommand.ReadFileCommandBuilder builder);
}