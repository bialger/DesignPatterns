using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers.ConnectQueryHandlers;

public class ConnectTypeQueryParametersHandler : QueryParametersHandlerBase<ConnectCommandParameters.Builder>
{
    private const string TypeFlag = "-m";
    private const string LocalTypeName = "local";

    public override ConnectCommandParameters.Builder Handle(
        IEnumerator<string> arguments,
        ConnectCommandParameters.Builder builder)
    {
        if (arguments.Current != TypeFlag)
        {
            return NextHandler is null ? builder : NextHandler.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return builder;
        }

        IFileSystemFactory? fileSystemFactory = arguments.Current switch
        {
            LocalTypeName => new LocalFileSystem.Factory(),
            _ => null,
        };

        if (fileSystemFactory is not null)
        {
            builder.WithFileSystemFactory(fileSystemFactory);
        }

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}
