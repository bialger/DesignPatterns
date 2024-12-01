using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.RenameFileQueryHandlers;

public class RenameFileOldPathQueryParametersHandler : QueryParametersHandlerBase<RenameFileCommandParameters.Builder>
{
    public override RenameFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommandParameters.Builder builder)
    {
        builder.WithOldPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}