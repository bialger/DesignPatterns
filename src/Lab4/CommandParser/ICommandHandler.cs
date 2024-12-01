using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface ICommandHandler
{
    ICommandHandler AddNext(ICommandHandler handler);

    ICommand? Handle(IEnumerator<string> arguments);
}