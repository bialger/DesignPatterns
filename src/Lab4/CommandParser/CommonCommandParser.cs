using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public class CommonCommandParser : ICommandParser
{
    private readonly ICommandHandler _handler;

    private CommonCommandParser(ICommandHandler handler)
    {
        _handler = handler;
    }

    public IEnumerable<ICommandBuilder> Parse(IEnumerable<string> arguments)
    {
        using IEnumerator<string> request = arguments.GetEnumerator();
        ICommandBuilder? builder = null;
        List<ICommandBuilder> result = [];

        while (request.MoveNext())
        {
            builder = _handler.Handle(request, builder);

            if (builder is not null)
            {
                result.Add(builder);
            }
        }

        return result;
    }

    public class CommonCommandParserBuilder
    {
        private ICommandHandler? _handler;

        public CommonCommandParserBuilder AddHandler(ICommandHandler handler)
        {
            if (_handler is null)
            {
                _handler = handler;
            }
            else
            {
                _handler.AddNext(handler);
            }

            return this;
        }

        public ICommandParser Build()
        {
            if (_handler is null)
            {
                throw new ArgumentNullException(nameof(_handler), "Handler is not set.");
            }

            return new CommonCommandParser(_handler);
        }
    }
}
