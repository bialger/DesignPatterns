using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.RenameFileHandlers;

public interface IRenameFileDataCommandHandler
{
    public IRenameFileDataCommandHandler AddNext(IRenameFileDataCommandHandler handler);

    public RenameFileCommand.RenameFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommand.RenameFileCommandBuilder builder);
}