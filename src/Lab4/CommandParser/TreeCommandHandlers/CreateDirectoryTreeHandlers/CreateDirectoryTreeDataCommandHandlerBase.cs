using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.CreateDirectoryTreeHandlers;

public abstract class CreateDirectoryTreeDataCommandHandlerBase : ICreateDirectoryTreeDataCommandHandler
{
    protected ICreateDirectoryTreeDataCommandHandler? NextHandler { get; private set; }

    public ICreateDirectoryTreeDataCommandHandler AddNext(ICreateDirectoryTreeDataCommandHandler handler)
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

    public abstract CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder builder);
}