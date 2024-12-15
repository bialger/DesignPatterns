using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class CopyFileCommand : ICommand, IEquatable<CopyFileCommand>
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public CopyFileCommand(CopyFileCommandParameters parameters)
    {
        _sourcePath = parameters.SourcePath;
        _destinationPath = parameters.DestinationPath;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        FileOperationResult result = context.FileSystem.CopyFile(_sourcePath, _destinationPath);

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
            _ => throw new OperationCanceledException(),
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
}
