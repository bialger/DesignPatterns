using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;

public class DisconnectQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "disconnect";

    public override CommandParsingResult Handle(IEnumerator<string> arguments)
    {
        CommandParsingResult stoppedFailure = new CommandParsingResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        arguments.MoveNext();

        return new CommandParsingResult.Success(new DisconnectCommand());
    }
}