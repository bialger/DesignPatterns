using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public class CommonCommandParser : ICommandParser
{
    private readonly IQueryHandler _handler;

    public CommonCommandParser(IQueryHandler handler)
    {
        _handler = handler;
    }

    public CommandCreationResult Parse(IEnumerable<string> arguments)
    {
        using IEnumerator<string> request = arguments.GetEnumerator();

        while (request.MoveNext())
        {
            CommandCreationResult result = _handler.Handle(request);

            if (result is not null)
            {
                return result;
            }
        }

        return new CommandCreationResult.Failure(new NoSuchCommandWriter());
    }
}
