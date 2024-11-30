using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public class CommonCommandParser : ICommandParser
{
    private readonly ICommandHandler _handler;

    public CommonCommandParser(ICommandHandler handler)
    {
        _handler = handler;
    }

    public ICommand? Parse(IEnumerable<string> arguments)
    {
        using IEnumerator<string> request = arguments.GetEnumerator();

        while (request.MoveNext())
        {
            ICommandBuilder? builder = _handler.Handle(request);

            if (builder is not null)
            {
                return builder.Build();
            }
        }

        return null;
    }
}
