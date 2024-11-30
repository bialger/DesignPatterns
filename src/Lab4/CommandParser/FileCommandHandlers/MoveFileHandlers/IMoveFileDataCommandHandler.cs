using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.MoveFileHandlers;

public interface IMoveFileDataCommandHandler
{
    public IMoveFileDataCommandHandler AddNext(IMoveFileDataCommandHandler handler);

    public MoveFileCommand.MoveFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        MoveFileCommand.MoveFileCommandBuilder builder);
}