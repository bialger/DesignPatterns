using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class FileQueryHandler : CommandHandlerBase
{
    public override ICommand? Handle(IEnumerator<string> arguments)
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