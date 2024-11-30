using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class RenameFileCommand : ICommand, IEquatable<RenameFileCommand>
{
    private readonly string _oldPath;
    private readonly string _newName;

    public RenameFileCommand(IFileSystem fileSystem, string oldPath, string newName)
    {
        FileSystem = fileSystem;
        _oldPath = oldPath;
        _newName = newName;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        FileOperationResult result = FileSystem.RenameFile(_oldPath, _newName);

        if (result is FileOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"Renamed to {success.Result} succesfully.");
        }

        IErrorWriter errorWriter = result switch
        {
            FileOperationResult.NotExistsFailure => new NotExistsWriter(_oldPath, _newName),
            FileOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_oldPath, _newName),
            FileOperationResult.IsDirectoryFailure => new IsFileWriter(_oldPath, _newName),
            FileOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new ArgumentOutOfRangeException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(RenameFileCommand? other)
    {
        return other is not null && _newName == other._newName && _oldPath == other._oldPath;
    }

    public bool Equals(ICommand? other)
    {
        return other is RenameFileCommand renameFileCommand && Equals(renameFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is RenameFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _oldPath.GetHashCode(StringComparison.InvariantCulture) ^
               _newName.GetHashCode(StringComparison.InvariantCulture);
    }

    public class RenameFileCommandBuilder : ICommandBuilder
    {
        private string? _oldPath;
        private string? _newName;
        private IFileSystem? _fileSystem;

        public ICommandBuilder SetFileSystem(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            return this;
        }

        public ICommandBuilder SetOldPath(string oldPath)
        {
            _oldPath = oldPath;
            return this;
        }

        public ICommandBuilder SetNewName(string newName)
        {
            _newName = newName;
            return this;
        }

        public ICommand Build()
        {
            if (_fileSystem is null)
            {
                throw new ArgumentNullException(nameof(_fileSystem), "File system is not set");
            }

            if (_oldPath is null)
            {
                throw new ArgumentNullException(nameof(_oldPath), "Source path is not set.");
            }

            if (_newName is null)
            {
                throw new ArgumentNullException(nameof(_newName), "Destination path is not set.");
            }

            return new RenameFileCommand(_fileSystem, _oldPath, _newName);
        }
    }
}
