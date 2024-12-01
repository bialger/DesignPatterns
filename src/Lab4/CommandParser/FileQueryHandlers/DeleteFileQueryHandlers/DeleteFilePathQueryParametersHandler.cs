using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.DeleteFileQueryHandlers;

public class DeleteFilePathQueryParametersHandler : QueryParametersHandlerBase<DeleteFileCommandParameters.Builder>
{
    public override DeleteFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        DeleteFileCommandParameters.Builder builder)
    {
        builder.WithPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}