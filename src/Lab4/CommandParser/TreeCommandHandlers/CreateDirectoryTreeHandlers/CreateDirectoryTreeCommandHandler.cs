using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeCommandHandlers.CreateDirectoryTreeHandlers;

public class CreateDirectoryTreeCommandHandler : CommandHandlerBase
{
    private readonly IDataCommandHandler<CreateDirectoryTreeCommandParameters.Builder> _nextLevelHandler;

    public CreateDirectoryTreeCommandHandler(
        IDataCommandHandler<CreateDirectoryTreeCommandParameters.Builder> nextLevelHandler)
    {
        _nextLevelHandler = nextLevelHandler;
    }

    public override ICommand? Handle(IEnumerator<string> arguments)
    {
        if (arguments.Current != "list") return NextHandler?.Handle(arguments);

        var commandBuilder = new CreateDirectoryTreeCommandParameters.Builder();

        if (!arguments.MoveNext()) return null;

        CreateDirectoryTreeCommandParameters.Builder? builder = _nextLevelHandler.Handle(arguments, commandBuilder);

        if (builder is null) return null;

        return new CreateDirectoryTreeCommand(builder.Build());
    }
}