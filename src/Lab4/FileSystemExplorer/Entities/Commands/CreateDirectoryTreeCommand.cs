using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class CreateDirectoryTreeCommand : ICommand, IEquatable<CreateDirectoryTreeCommand>
{
    private readonly int _depth;
    private readonly OutputFormatter _formatter;

    public CreateDirectoryTreeCommand(IFileSystem fileSystem, int depth, OutputFormatter formatter)
    {
        FileSystem = fileSystem;
        _depth = depth;
        _formatter = formatter;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        DirectoryOperationResult directoryResult = FileSystem.CreateDirectoryTree(_depth, _formatter);

        if (directoryResult is DirectoryOperationResult.Success success)
        {
            return new CommandExecutionResult.Success(success.Result);
        }

        IErrorWriter errorWriter = directoryResult switch
        {
            DirectoryOperationResult.NotExistsFailure => new NotExistsWriter("root"),
            DirectoryOperationResult.AccessDeniedFailure => new AccessDeniedWriter("root"),
            DirectoryOperationResult.IsFileFailure => new IsFileWriter("root"),
            DirectoryOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new ArgumentOutOfRangeException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(CreateDirectoryTreeCommand? other)
    {
        return other is not null && _depth == other._depth;
    }

    public bool Equals(ICommand? other)
    {
        return other is CreateDirectoryTreeCommand createDirectoryTreeCommand && Equals(createDirectoryTreeCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is CreateDirectoryTreeCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _depth.GetHashCode();
    }

    public class CreateDirectoryTreeCommandBuilder : ICommandBuilder
    {
        private IFileSystem? _fileSystem;
        private int? _depth;
        private OutputFormatter _formatter = new OutputFormatter.OutputFormatterBuilder().Build();

        public ICommandBuilder SetFileSystem(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            return this;
        }

        public ICommandBuilder SetDepth(int depth)
        {
            _depth = depth;
            return this;
        }

        public ICommandBuilder SetFormatter(OutputFormatter formatter)
        {
            _formatter = formatter;
            return this;
        }

        public ICommand Build()
        {
            if (_fileSystem is null)
            {
                throw new InvalidOperationException("File system is not set.");
            }

            if (_depth is null)
            {
                throw new InvalidOperationException("Depth is not set.");
            }

            return new CreateDirectoryTreeCommand(_fileSystem, _depth.Value, _formatter);
        }
    }
}
