using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;

public class DeleteFileQueryHandler : IQueryHandlerBase
{
    private const string CommandName = "delete";
    private readonly IQueryParametersHandler<DeleteFileCommandParameters.Builder> _nextLevelParametersHandler;

    public DeleteFileQueryHandler(IQueryParametersHandler<DeleteFileCommandParameters.Builder> nextLevelHandler)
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

        var commandBuilder = new DeleteFileCommandParameters.Builder();

        if (!arguments.MoveNext())
        {
            return new CommandCreationResult.Failure(new NoParametersPassedWriter());
        }

        DeleteFileCommandParameters.Builder builder = _nextLevelParametersHandler.Handle(arguments, commandBuilder);
        DeleteFileCommandParameters parameters = builder.Build();

        if (string.IsNullOrEmpty(parameters.Path))
        {
            return new CommandCreationResult.Failure(new NoPathWriter());
        }

        return new CommandCreationResult.Success(new DeleteFileCommand(parameters));
    }
}