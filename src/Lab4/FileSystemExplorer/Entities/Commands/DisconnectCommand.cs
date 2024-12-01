using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class DisconnectCommand : ICommand, IEquatable<DisconnectCommand>
{
    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        context.FileSystem.Disconnect();
        context.FileSystem = new NoneFileSystem();
        return new CommandExecutionResult.Success($"Disconnected from file system successfully.");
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
}
