using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers.ConnectQueryHandlers;

public class ConnectTypeQueryParametersHandler : QueryParametersHandlerBase<ConnectCommandParameters.Builder>
{
    private const string TypeFlag = "-m";
    private const string LocalTypeName = "local";

    public override ConnectCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        ConnectCommandParameters.Builder builder)
    {
        if (arguments.Current != TypeFlag)
        {
            return NextHandler?.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        IFileSystem? fileSystem = arguments.Current switch
        {
            LocalTypeName => new LocalFileSystem(null),
            _ => null,
        };

        if (fileSystem is not null)
        {
            builder.WithFileSystem(fileSystem);
        }

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}
