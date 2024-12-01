using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class ConnectCommand : ICommand, IEquatable<ConnectCommand>
{
    private readonly string _path;
    private readonly IFileSystem _fileSystem;

    public ConnectCommand(ConnectCommandParameters parameters)
    {
        _path = parameters.Path;
        _fileSystem = parameters.FileSystem ?? new LocalFileSystem(null);
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        DirectoryOperationResult directoryResult = _fileSystem.Connect(_path);

        if (directoryResult is DirectoryOperationResult.Success success)
        {
            context.FileSystem = _fileSystem;
            return new CommandExecutionResult.Success($"Connected to the path '{success.Result}'.");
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

    public bool Equals(ConnectCommand? other)
    {
        return other is not null && _path == other._path;
    }

    public bool Equals(ICommand? other)
    {
        return other is ConnectCommand connectCommand && Equals(connectCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is ConnectCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode(StringComparison.InvariantCulture);
    }
}
