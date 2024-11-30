using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.GoToDirectoryHandlers;

public interface IGoToDirectoryDataCommandHandler
{
    public IGoToDirectoryDataCommandHandler AddNext(IGoToDirectoryDataCommandHandler handler);

    public GoToDirectoryCommand.GoToDirectoryCommandBuilder? Handle(
        IEnumerator<string> arguments,
        GoToDirectoryCommand.GoToDirectoryCommandBuilder builder);
}