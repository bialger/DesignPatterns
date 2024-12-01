using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.CopyFileQueryHandlers;

public class CopyFileDestinationPathQueryHandler : DataCommandHandlerBase<BinaryCommandParameters.Builder>
{
    public override BinaryCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        BinaryCommandParameters.Builder builder)
    {
        builder.WithSecondPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}