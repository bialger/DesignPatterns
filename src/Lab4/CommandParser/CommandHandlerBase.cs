using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public abstract class CommandHandlerBase : ICommandHandler
{
    protected ICommandHandler? NextHandler { get; private set; }

    public ICommandHandler AddNext(ICommandHandler handler)
    {
        if (NextHandler is null)
        {
            NextHandler = handler;
        }
        else
        {
            NextHandler.AddNext(handler);
        }

        return this;
    }

    public abstract ICommandBuilder? Handle(IEnumerator<string> arguments, ICommandBuilder? commandBuilder);
}
