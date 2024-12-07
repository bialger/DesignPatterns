using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;

public class DisconnectQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "disconnect";

    public override CommandCreationResult Handle(IEnumerator<string> arguments)
    {
        CommandCreationResult stoppedFailure = new CommandCreationResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        arguments.MoveNext();

        return new CommandCreationResult.Success(new DisconnectCommand());
    }
}