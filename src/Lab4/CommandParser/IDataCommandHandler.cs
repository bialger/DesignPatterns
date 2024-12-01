namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public interface IDataCommandHandler<TBuilder>
{
    IDataCommandHandler<TBuilder> AddNext(IDataCommandHandler<TBuilder> handler);

    TBuilder? Handle(IEnumerator<string> arguments, TBuilder builder);
}