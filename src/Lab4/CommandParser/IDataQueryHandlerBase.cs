namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public abstract class IDataQueryHandlerBase<TBuilder> : IDataQueryHandler<TBuilder>
{
    protected IDataQueryHandler<TBuilder>? NextHandler { get; private set; }

    public IDataQueryHandler<TBuilder> AddNext(IDataQueryHandler<TBuilder> handler)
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