using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.RenameFileQueryHandlers;

public class RenameFileNewNameQueryParametersHandler : QueryParametersHandlerBase<RenameFileCommandParameters.Builder>
{
    public override RenameFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        RenameFileCommandParameters.Builder builder)
    {
        builder.WithNewName(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}