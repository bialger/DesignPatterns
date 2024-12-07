using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers;

public class TreeQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "tree";

    public override CommandCreationResult Handle(IEnumerator<string> arguments)
    {
        CommandCreationResult stoppedFailure = new CommandCreationResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        if (!arguments.MoveNext()) return stoppedFailure;

        return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
    }
}
