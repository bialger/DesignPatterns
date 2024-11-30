using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.DeleteFileHandlers;

public class DeleteFilePathCommandHandler : DeleteFileDataCommandHandlerBase
{
    public override DeleteFileCommand.DeleteFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        DeleteFileCommand.DeleteFileCommandBuilder builder)
    {
        builder.SetPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}