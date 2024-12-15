using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class GoToDirectoryCommand : ICommand, IEquatable<GoToDirectoryCommand>
{
    private readonly string _path;

    public GoToDirectoryCommand(GoToDirectoryCommandParameters parameters)
    {
        _path = parameters.Path;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        DirectoryOperationResult directoryResult = context.FileSystem.GoToDirectory(_path);

        if (directoryResult is DirectoryOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"Switched to the path '{success.Result}'.");
        }

        IErrorWriter errorWriter = directoryResult switch
        {
            DirectoryOperationResult.NotExistsFailure => new NotExistsWriter(_path),
            DirectoryOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_path),
            DirectoryOperationResult.IsFileFailure => new IsFileWriter(_path),
            DirectoryOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new OperationCanceledException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(GoToDirectoryCommand? other)
    {
        return other is not null && _path == other._path;
    }

    public bool Equals(ICommand? other)
    {
        return other is GoToDirectoryCommand goToDirectoryCommand && Equals(goToDirectoryCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is GoToDirectoryCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode(StringComparison.InvariantCulture);
    }
}
