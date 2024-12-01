namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public abstract class DataCommandHandlerBase<TBuilder> : IDataCommandHandler<TBuilder>
{
    protected IDataCommandHandler<TBuilder>? NextHandler { get; private set; }

    public IDataCommandHandler<TBuilder> AddNext(IDataCommandHandler<TBuilder> handler)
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

    public abstract TBuilder? Handle(IEnumerator<string> arguments, TBuilder builder);
}