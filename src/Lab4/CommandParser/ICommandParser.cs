using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface ICommandParser
{
    CommandParsingResult Parse(IEnumerable<string> arguments);
}
