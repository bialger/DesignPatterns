using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.GoToDirectoryHandlers;

public class GoToDirectoryPathCommandHandler : GoToDirectoryDataCommandHandlerBase
{
    public override GoToDirectoryCommand.GoToDirectoryCommandBuilder? Handle(
        IEnumerator<string> arguments,
        GoToDirectoryCommand.GoToDirectoryCommandBuilder builder)
    {
        builder.SetPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}