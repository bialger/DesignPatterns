using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface ICommandParser
{
    IEnumerable<ICommandBuilder> Parse(IEnumerable<string> arguments);
}
