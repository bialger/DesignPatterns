using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class ConnectCommand : ICommand, IEquatable<ConnectCommand>
{
    private readonly string _path;
    private readonly IFileSystemFactory _fileSystemFactory;

    public ConnectCommand(ConnectCommandParameters parameters)
    {
        _path = parameters.Path;
        _fileSystemFactory = parameters.FileSystemFactory ?? new NoneFileSystem.Factory();
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        ConnectionResult connectionResult = _fileSystemFactory.Create(_path);

        if (connectionResult is ConnectionResult.Success success)
        {
            context.FileSystem = success.FileSystem;
            return new CommandExecutionResult.Success($"Connected to the path '{_path}'.");
        }

        IErrorWriter errorWriter = connectionResult switch
        {
            ConnectionResult.NotExistsFailure => new NotExistsWriter(_path),
            ConnectionResult.AccessDeniedFailure => new AccessDeniedWriter(_path),
            ConnectionResult.IsFileFailure => new IsFileWriter(_path),
            ConnectionResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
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
