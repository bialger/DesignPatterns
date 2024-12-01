namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface IQueryParametersHandler<TBuilder>
{
    IQueryParametersHandler<TBuilder> AddNext(IQueryParametersHandler<TBuilder> parametersHandler);

    TBuilder? Handle(IEnumerator<string> arguments, TBuilder builder);
}