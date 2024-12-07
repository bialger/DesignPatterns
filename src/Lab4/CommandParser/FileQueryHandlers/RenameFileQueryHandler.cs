using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class RenameFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "rename";
    private readonly IQueryParametersHandler<RenameFileCommandParameters.Builder> _nextLevelParametersHandler;

    public RenameFileQueryHandler(IQueryParametersHandler<RenameFileCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new RenameFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        RenameFileCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        RenameFileCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.OldPath))
        {
            return new CommandCreationResult.Failure(new NoOldPathWriter());
        }

        if (string.IsNullOrEmpty(parameters.NewName))
        {
            return new CommandCreationResult.Failure(new NoNewNameWriter());
        }

        return new CommandCreationResult.Success(new RenameFileCommand(parameters));
    }
}