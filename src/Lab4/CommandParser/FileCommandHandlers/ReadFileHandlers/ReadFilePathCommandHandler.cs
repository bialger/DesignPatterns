using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.ReadFileHandlers;

public class ReadFilePathCommandHandler : ReadFileDataCommandHandlerBase
{
    public override ReadFileCommand.ReadFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommand.ReadFileCommandBuilder builder)
    {
        builder.SetPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}