using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.MoveFileQueryHandlers;

public class MoveFileDestinationPathQueryParametersHandler : QueryParametersHandlerBase<MoveFileCommandParameters.Builder>
{
    public override MoveFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        MoveFileCommandParameters.Builder builder)
    {
        builder.WithDestinationPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}