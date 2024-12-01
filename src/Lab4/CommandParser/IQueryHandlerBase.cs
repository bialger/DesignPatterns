using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public abstract class IQueryHandlerBase : IQueryHandler
{
    protected IQueryHandler? NextHandler { get; private set; }

    public IQueryHandler AddNext(IQueryHandler handler)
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

    public abstract ICommand? Handle(IEnumerator<string> arguments);
}
