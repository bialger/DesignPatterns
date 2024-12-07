using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class ReadFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "show";
    private readonly IQueryParametersHandler<ReadFileCommandParameters.Builder> _nextLevelParametersHandler;

    public ReadFileQueryHandler(IQueryParametersHandler<ReadFileCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelParametersHandler = nextLevelHandler;
    }

    public override CommandCreationResult Handle(IEnumerator<string> arguments)
    {
        CommandCreationResult stoppedFailure = new CommandCreationResult.Failure(new NoSuchCommandWriter());

        if (arguments.Current != CommandName)
        {
            return NextHandler is null ? stoppedFailure : NextHandler.Handle(arguments);
        }

        var commandBuilder = new ReadFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        ReadFileCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        ReadFileCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.Path))
        {
            return new CommandCreationResult.Failure(new NoPathWriter());
        }

        if (parameters.Writer is null)
        {
            return new CommandCreationResult.Failure(new IncorrectOutputModeWriter());
        }

        return new CommandCreationResult.Success(new ReadFileCommand(parameters));
    }
}