using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class CopyFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "copy";
    private readonly IQueryParametersHandler<CopyFileCommandParameters.Builder> _nextLevelParametersHandler;

    public CopyFileQueryHandler(IQueryParametersHandler<CopyFileCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new CopyFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        CopyFileCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        CopyFileCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.SourcePath))
        {
            return new CommandCreationResult.Failure(new NoSourcePathWriter());
        }

        if (string.IsNullOrEmpty(parameters.DestinationPath))
        {
            return new CommandCreationResult.Failure(new NoDestinationPathWriter());
        }

        return new CommandCreationResult.Success(new CopyFileCommand(parameters));
    }
}