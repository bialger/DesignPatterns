using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.CreateDirectoryTreeHandlers;

public class CreateDirectoryTreeDepthCommandHandler : CreateDirectoryTreeDataCommandHandlerBase
{
    public override CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder? Handle(
        IEnumerator<string> arguments,
        CreateDirectoryTreeCommand.CreateDirectoryTreeCommandBuilder builder)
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

        builder.SetDepth(depth);

        if (arguments.MoveNext() && NextHandler is not null)
        {
            return NextHandler.Handle(arguments, builder);
        }

        return builder;
    }
}