using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public class DisconnectCommandHandler : CommandHandlerBase
{
    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "disconnect")
        {
            return NextHandler?.Handle(arguments);
        }

        arguments.MoveNext();

        return new DisconnectCommand.DisconnectCommandBuilder();
    }
}