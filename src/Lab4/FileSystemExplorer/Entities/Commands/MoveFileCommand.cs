using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class MoveFileCommand : ICommand, IEquatable<MoveFileCommand>
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public MoveFileCommand(MoveFileCommandParameters parameters)
    {
        _sourcePath = parameters.SourcePath;
        _destinationPath = parameters.DestinationPath;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        FileOperationResult result = context.FileSystem.MoveFile(_sourcePath, _destinationPath);

        if (result is FileOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"Moved to {success.Result} succesfully.");
        }

        IErrorWriter errorWriter = result switch
        {
            FileOperationResult.NotExistsFailure => new NotExistsWriter(_sourcePath, _destinationPath),
            FileOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_sourcePath, _destinationPath),
            FileOperationResult.IsDirectoryFailure => new IsFileWriter(_sourcePath, _destinationPath),
            FileOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new OperationCanceledException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(MoveFileCommand? other)
    {
        return other is not null && _destinationPath == other._destinationPath && _sourcePath == other._sourcePath;
    }

    public bool Equals(ICommand? other)
    {
        return other is MoveFileCommand moveFileCommand && Equals(moveFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is MoveFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _sourcePath.GetHashCode(StringComparison.InvariantCulture) ^
               _destinationPath.GetHashCode(StringComparison.InvariantCulture);
    }
}
