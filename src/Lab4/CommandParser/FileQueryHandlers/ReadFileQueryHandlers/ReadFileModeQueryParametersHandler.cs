using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.ReadFileQueryHandlers;

public class ReadFileModeQueryParametersHandler : QueryParametersHandlerBase<ReadFileCommandParameters.Builder>
{
    private const string ModeFlag = "-m";
    private const string ConsoleModeName = "console";

    public override ReadFileCommandParameters.Builder Handle(
        IEnumerator<string> arguments,
        ReadFileCommandParameters.Builder builder)
    {
        if (arguments.Current != ModeFlag)
        {
            return NextHandler is null ? builder : NextHandler.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return builder;
        }

        IWriter? writer = arguments.Current switch
        {
            ConsoleModeName => new ConsoleWriter(),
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