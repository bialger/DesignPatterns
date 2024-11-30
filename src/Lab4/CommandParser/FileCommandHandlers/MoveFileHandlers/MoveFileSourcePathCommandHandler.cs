using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.MoveFileHandlers;

public class MoveFileSourcePathCommandHandler : MoveFileDataCommandHandlerBase
{
    public override MoveFileCommand.MoveFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        MoveFileCommand.MoveFileCommandBuilder builder)
    {
        builder.SetSourcePath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}