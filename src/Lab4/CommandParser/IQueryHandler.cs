using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface IQueryHandler
{
    IQueryHandler AddNext(IQueryHandler handler);

    ICommand? Handle(IEnumerator<string> arguments);
}