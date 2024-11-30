using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.RenameFileHandlers;

public class RenameFileOldPathCommandHandler : RenameFileDataCommandHandlerBase
{
    public override RenameFileCommand.RenameFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommand.RenameFileCommandBuilder builder)
    {
        builder.SetOldPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}