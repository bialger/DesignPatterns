namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface IDataQueryHandler<TBuilder>
{
    IDataQueryHandler<TBuilder> AddNext(IDataQueryHandler<TBuilder> handler);

    TBuilder? Handle(IEnumerator<string> arguments, TBuilder builder);
}