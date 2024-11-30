using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.DeleteFileHandlers;

public interface IDeleteFileDataCommandHandler
{
    public IDeleteFileDataCommandHandler AddNext(IDeleteFileDataCommandHandler handler);

    public DeleteFileCommand.DeleteFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        DeleteFileCommand.DeleteFileCommandBuilder builder);
}