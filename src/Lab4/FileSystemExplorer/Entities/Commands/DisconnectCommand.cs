using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class DisconnectCommand : ICommand, IEquatable<DisconnectCommand>
{
    public DisconnectCommand(IFileSystem fileSystem)
    {
        FileSystem = fileSystem;
    }

    public IFileSystem FileSystem { get; }

    public CommandExecutionResult Execute()
    {
        FileSystem.Disconnect();
        return new CommandExecutionResult.Success($"Disconnected from {FileSystem.CurrentRoot} successfully.");
    }

    public bool Equals(DisconnectCommand? other)
    {
        return other is not null;
    }

    public bool Equals(ICommand? other)
    {
        return other is DisconnectCommand;
    }

    public override bool Equals(object? obj)
    {
        return obj is DisconnectCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return 0;
    }

    public class DisconnectCommandBuilder : ICommandBuilder
    {
        private IFileSystem? _fileSystem;

        public ICommandBuilder SetFileSystem(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            return this;
        }

        public ICommand Build()
        {
            if (_fileSystem is null)
            {
                throw new ArgumentNullException(nameof(_fileSystem), "File system is not set.");
            }

            return new DisconnectCommand(_fileSystem);
        }
    }
}
