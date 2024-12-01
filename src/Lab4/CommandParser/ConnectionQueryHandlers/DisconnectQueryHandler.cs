using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;

public class DisconnectQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "disconnect";

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != CommandName)
        {
            return NextHandler?.Handle(arguments);
        }

        arguments.MoveNext();

        return new DisconnectCommand();
    }
}