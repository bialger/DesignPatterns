using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.GoToDirectoryHandlers;

public abstract class GoToDirectoryDataCommandHandlerBase : IGoToDirectoryDataCommandHandler
{
    protected IGoToDirectoryDataCommandHandler? NextHandler { get; private set; }

    public IGoToDirectoryDataCommandHandler AddNext(IGoToDirectoryDataCommandHandler handler)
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

    public abstract GoToDirectoryCommand.GoToDirectoryCommandBuilder? Handle(
        IEnumerator<string> arguments,
        GoToDirectoryCommand.GoToDirectoryCommandBuilder builder);
}