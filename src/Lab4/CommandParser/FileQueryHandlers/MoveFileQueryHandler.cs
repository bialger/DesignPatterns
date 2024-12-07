using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class MoveFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "move";
    private readonly IQueryParametersHandler<MoveFileCommandParameters.Builder> _nextLevelParametersHandler;

    public MoveFileQueryHandler(IQueryParametersHandler<MoveFileCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new MoveFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        MoveFileCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        MoveFileCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.SourcePath))
        {
            return new CommandCreationResult.Failure(new NoSourcePathWriter());
        }

        if (string.IsNullOrEmpty(parameters.DestinationPath))
        {
            return new CommandCreationResult.Failure(new NoDestinationPathWriter());
        }

        return new CommandCreationResult.Success(new MoveFileCommand(parameters));
    }
}