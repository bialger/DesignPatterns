using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.CreateDirectoryTreeHandlers;

public interface ICreateDirectoryTreeDataCommandHandler
{
    public ICreateDirectoryTreeDataCommandHandler AddNext(ICreateDirectoryTreeDataCommandHandler handler);

    public CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder builder);
}