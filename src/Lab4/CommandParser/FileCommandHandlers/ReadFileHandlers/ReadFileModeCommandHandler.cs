using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers.ReadFileHandlers;

public class ReadFileModeCommandHandler : ReadFileDataCommandHandlerBase
{
    public override ReadFileCommand.ReadFileCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommand.ReadFileCommandBuilder builder)
    {
        if (arguments.Current != "-m")
        {
            return NextHandler?.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        // No mode specified in the task
        IWriter? writer = arguments.Current switch
        {
            "console" => new ConsoleWriter(),
            _ => null,
        };

        if (writer is not null)
        {
            builder.SetWriter(writer);
        }

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}