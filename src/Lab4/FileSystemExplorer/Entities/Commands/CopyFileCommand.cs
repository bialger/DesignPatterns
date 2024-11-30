using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class CopyFileCommand : ICommand, IEquatable<CopyFileCommand>
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public CopyFileCommand(IFileSystem fileSystem, string sourcePath, string destinationPath)
    {
        FileSystem = fileSystem;
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        FileOperationResult result = FileSystem.CopyFile(_sourcePath, _destinationPath);

        if (result is FileOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"Copied to {success.Result} successfully.");
        }

        IErrorWriter errorWriter = result switch
        {
            FileOperationResult.NotExistsFailure => new NotExistsWriter(_sourcePath, _destinationPath),
            FileOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_sourcePath, _destinationPath),
            FileOperationResult.IsDirectoryFailure => new IsFileWriter(_sourcePath, _destinationPath),
            FileOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new ArgumentOutOfRangeException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(CopyFileCommand? other)
    {
        return other is not null && _destinationPath == other._destinationPath && _sourcePath == other._sourcePath;
    }

    public bool Equals(ICommand? other)
    {
        return other is CopyFileCommand copyFileCommand && Equals(copyFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is CopyFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _sourcePath.GetHashCode(StringComparison.InvariantCulture) ^
               _destinationPath.GetHashCode(StringComparison.InvariantCulture);
    }

    public class CopyFileCommandBuilder : ICommandBuilder
    {
        private string? _sourcePath;
        private string? _destinationPath;
        private IFileSystem? _fileSystem;

        public ICommandBuilder SetFileSystem(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            return this;
        }

        public ICommandBuilder SetSourcePath(string sourcePath)
        {
            _sourcePath = sourcePath;
            return this;
        }

        public ICommandBuilder SetDestinationPath(string destinationPath)
        {
            _destinationPath = destinationPath;
            return this;
        }

        public ICommand Build()
        {
            if (_fileSystem is null)
            {
                throw new ArgumentNullException(nameof(_fileSystem), "File system is not set");
            }

            if (_sourcePath is null)
            {
                throw new ArgumentNullException(nameof(_sourcePath), "Source path is not set.");
            }

            if (_destinationPath is null)
            {
                throw new ArgumentNullException(nameof(_destinationPath), "Destination path is not set.");
            }

            return new CopyFileCommand(_fileSystem, _sourcePath, _destinationPath);
        }
    }
}
