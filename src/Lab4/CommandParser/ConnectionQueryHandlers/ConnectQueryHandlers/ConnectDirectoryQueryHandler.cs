using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers.ConnectQueryHandlers;

public class ConnectDirectoryQueryHandler : DataCommandHandlerBase<ConnectCommandParameters.Builder>
{
    public override ConnectCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        ConnectCommandParameters.Builder builder)
    {
        builder.WithPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}