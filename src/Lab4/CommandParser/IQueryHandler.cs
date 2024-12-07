using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface IQueryHandler
{
    IQueryHandler AddNext(IQueryHandler handler);

    CommandCreationResult Handle(IEnumerator<string> arguments);
}