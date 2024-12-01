using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class RenameFileCommand : ICommand, IEquatable<RenameFileCommand>
{
    private readonly string _oldPath;
    private readonly string _newName;

    public RenameFileCommand(BinaryCommandParameters parameters)
    {
        _oldPath = parameters.FirstPath;
        _newName = parameters.SecondPath;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        FileOperationResult result = context.FileSystem.RenameFile(_oldPath, _newName);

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
            _ => throw new OperationCanceledException(),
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
}
