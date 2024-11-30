using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class ReadFileCommand : ICommand, IEquatable<ReadFileCommand>
{
    private readonly string _path;

    public ReadFileCommand(IFileSystem fileSystem, string path)
    {
        FileSystem = fileSystem;
        _path = path;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        FileOperationResult result = FileSystem.ReadFile(_path);

        if (result is FileOperationResult.Success success)
        {
            return new CommandExecutionResult.Success(success.Result);
        }

        IErrorWriter errorWriter = result switch
        {
            FileOperationResult.NotExistsFailure => new NotExistsWriter(_path),
            FileOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_path),
            FileOperationResult.IsDirectoryFailure => new IsFileWriter(_path),
            FileOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new ArgumentOutOfRangeException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(ReadFileCommand? other)
    {
        return other is not null && _path == other._path;
    }

    public bool Equals(ICommand? other)
    {
        return other is ReadFileCommand readFileCommand && Equals(readFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is ReadFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode(StringComparison.InvariantCulture);
    }

    public class ReadFileCommandBuilder : ICommandBuilder
    {
        private string? _path;
        private IFileSystem? _fileSystem;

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

            return new ReadFileCommand(_fileSystem, _path);
        }
    }
}
