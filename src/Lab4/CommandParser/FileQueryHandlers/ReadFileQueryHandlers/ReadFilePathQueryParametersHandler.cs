using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.ReadFileQueryHandlers;

public class ReadFilePathQueryParametersHandler : QueryParametersHandlerBase<ReadFileCommandParameters.Builder>
{
    public override ReadFileCommandParameters.Builder? Handle(
        IEnumerator<string> arguments,
        ReadFileCommandParameters.Builder builder)
    {
        builder.WithPath(arguments.Current);

        if (arguments.MoveNext() && NextHandler is not null) return NextHandler.Handle(arguments, builder);

        return builder;
    }
}