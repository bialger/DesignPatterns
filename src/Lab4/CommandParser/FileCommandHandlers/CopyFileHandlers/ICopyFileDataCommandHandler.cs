using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.CopyFileHandlers;

public interface ICopyFileDataCommandHandler
{
    public ICopyFileDataCommandHandler AddNext(ICopyFileDataCommandHandler handler);

    public CopyFileCommand.CopyFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CopyFileCommand.CopyFileCommandBuilder builder);
}