using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface ICommandParser
{
    ICommand? Parse(IEnumerable<string> arguments);
}
