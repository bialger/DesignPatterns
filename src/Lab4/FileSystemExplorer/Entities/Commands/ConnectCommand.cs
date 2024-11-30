using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class ConnectCommand : ICommand, IEquatable<ConnectCommand>
{
    private readonly string _path;

    public ConnectCommand(IFileSystem fileSystem, string path)
    {
        FileSystem = fileSystem;
        _path = path;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        DirectoryOperationResult directoryResult = FileSystem.Connect(_path);

        if (directoryResult is DirectoryOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"Connected to the path '{success.Result}'.");
        }

        IErrorWriter errorWriter = directoryResult switch
        {
            DirectoryOperationResult.NotExistsFailure => new NotExistsWriter(_path),
            DirectoryOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_path),
            DirectoryOperationResult.IsFileFailure => new IsFileWriter(_path),
            DirectoryOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new ArgumentOutOfRangeException(),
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

    public class ConnectCommandBuilder : ICommandBuilder
    {
        private IFileSystem? _fileSystem;
        private string? _path;

        public ICommandBuilder SetFileSystem(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            return this;
        }

        public ICommandBuilder SetPath(string path)
        {
            _path = path;
            return this;
        }

        public ICommand Build()
        {
            if (_fileSystem is null)
            {
                throw new ArgumentNullException(nameof(_fileSystem), "File system is not set.");
            }

            if (_path is null)
            {
                throw new ArgumentNullException(nameof(_path), "Path is not set.");
            }

            return new ConnectCommand(_fileSystem, _path);
        }
    }
}
