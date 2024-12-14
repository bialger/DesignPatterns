using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public class CommonCommandParser : ICommandParser
{
    private readonly IQueryHandler _handler;

    public CommonCommandParser(IQueryHandler handler)
    {
        _handler = handler;
    }

    public CommandParsingResult Parse(IEnumerable<string> arguments)
    {
        using IEnumerator<string> request = arguments.GetEnumerator();
        CommandParsingResult endResult = new CommandParsingResult.Failure(new NoSuchCommandWriter());

        while (request.MoveNext())
        {
            CommandParsingResult result = _handler.Handle(request);

            if (result is CommandParsingResult.Success)
            {
                return result;
            }

            endResult = result;
        }

        return endResult;
    }
}
