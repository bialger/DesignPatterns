using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public class ConnectDirectoryCommandHandler : ConnectDataCommandHandlerBase
{
    public override ConnectCommand.ConnectCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ConnectCommand.ConnectCommandBuilder builder)
    {
        builder.SetPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}