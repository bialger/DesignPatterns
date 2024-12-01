using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.ReadFileQueryHandlers;

public class ReadFileModeQueryHandler : DataCommandHandlerBase<ReadFileCommandParameters.Builder>
{
    public override ReadFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommandParameters.Builder builder)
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
            builder.WithWriter(writer);
        }

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}