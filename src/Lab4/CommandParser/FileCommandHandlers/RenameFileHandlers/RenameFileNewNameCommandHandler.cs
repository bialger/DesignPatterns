using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.RenameFileHandlers;

public class RenameFileNewNameCommandHandler : RenameFileDataCommandHandlerBase
{
    public override RenameFileCommand.RenameFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommand.RenameFileCommandBuilder builder)
    {
        builder.SetNewName(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}