using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.CopyFileHandlers;

public class CopyFileDestinationPathCommandHandler : CopyFileDataCommandHandlerBase
{
    public override CopyFileCommand.CopyFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CopyFileCommand.CopyFileCommandBuilder builder)
    {
        builder.SetDestinationPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}