using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.GoToDirectoryHandlers;

public class GoToDirectoryPathCommandHandler : DataCommandHandlerBase<UnaryCommandParameters.Builder>
{
    public override UnaryCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        UnaryCommandParameters.Builder builder)
    {
        builder.WithPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}