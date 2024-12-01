namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public abstract class QueryParametersHandlerBase<TBuilder> : IQueryParametersHandler<TBuilder>
{
    protected IQueryParametersHandler<TBuilder>? NextHandler { get; private set; }

    public IQueryParametersHandler<TBuilder> AddNext(IQueryParametersHandler<TBuilder> parametersHandler)
    {
        if (NextHandler is null)
        {
            NextHandler = parametersHandler;
        }
        else
        {
            NextHandler.AddNext(parametersHandler);
        }

        return this;
    }

    public abstract TBuilder? Handle(IEnumerator<string> arguments, TBuilder builder);
}