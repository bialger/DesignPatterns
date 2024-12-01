using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers.CreateDirectoryTreeQueryHandlers;

public class CreateDirectoryTreeDepthQueryHandler : DataCommandHandlerBase<CreateDirectoryTreeCommandParameters.Builder>
{
    public override CreateDirectoryTreeCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        CreateDirectoryTreeCommandParameters.Builder builder)
    {
        if (arguments.Current != "-d")
        {
            return NextHandler?.Handle(arguments, builder);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        if (!int.TryParse(arguments.Current, out int depth))
        {
            return null;
        }

        builder.WithDepth(depth);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}