using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.CopyFileQueryHandlers;

public class CopyFileDestinationPathQueryParametersHandler : QueryParametersHandlerBase<CopyFileCommandParameters.Builder>
{
    public override CopyFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        CopyFileCommandParameters.Builder builder)
    {
        builder.WithDestinationPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}