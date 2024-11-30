using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileCommandHandlers;

public class FileCommandHandler : CommandHandlerBase
{
    public override ICommandBuilder? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "file")
        {
            return NextHandler?.Handle(arguments);
        }

        if (!arguments.MoveNext())
        {
            return null;
        }

        return NextHandler?.Handle(arguments);
    }
}