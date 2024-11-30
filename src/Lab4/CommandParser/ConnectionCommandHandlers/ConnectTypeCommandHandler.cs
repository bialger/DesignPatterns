using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public class ConnectTypeCommandHandler : ConnectDataCommandHandlerBase
{
    public override ConnectCommand.ConnectCommandBuilder? Handle(IEnumerator<string> arguments, ConnectCommand.ConnectCommandBuilder builder)
    {
        if (arguments.Current != "-m")
        {
            return NextHandler?.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        IFileSystem? fileSystem = arguments.Current switch
        {
            "local" => new LocalFileSystem(null),
            _ => null,
        };

        if (fileSystem is not null)
        {
            builder.SetFileSystem(fileSystem);
        }

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}