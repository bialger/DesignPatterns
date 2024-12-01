using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers.GoToDirectoryQueryHandlers;

public class GoToDirectoryPathQueryParametersHandler : QueryParametersHandlerBase<GoToDirectoryCommandParameters.Builder>
{
    public override GoToDirectoryCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        GoToDirectoryCommandParameters.Builder builder)
    {
        builder.WithPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}