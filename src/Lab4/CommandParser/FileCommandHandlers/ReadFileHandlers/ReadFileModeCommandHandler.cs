using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;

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
        OutputFormatter? formatter = arguments.Current switch
        {
            "normal" => new OutputFormatter.OutputFormatterBuilder().Build(),
            _ => null,
        };

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}