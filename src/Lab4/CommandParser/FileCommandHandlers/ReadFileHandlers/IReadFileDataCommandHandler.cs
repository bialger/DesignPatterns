using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.ReadFileHandlers;

public interface IReadFileDataCommandHandler
{
    public IReadFileDataCommandHandler AddNext(IReadFileDataCommandHandler handler);

    public ReadFileCommand.ReadFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommand.ReadFileCommandBuilder builder);
}