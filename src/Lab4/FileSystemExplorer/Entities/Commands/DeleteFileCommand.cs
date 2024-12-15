using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class DeleteFileCommand : ICommand, IEquatable<DeleteFileCommand>
{
    private readonly string _path;

    public DeleteFileCommand(DeleteFileCommandParameters parameters)
    {
        _path = parameters.Path;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        FileOperationResult result = context.FileSystem.DeleteFile(_path);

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
            _ => throw new OperationCanceledException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(DeleteFileCommand? other)
    {
        return other is not null && _path == other._path;
    }

    public bool Equals(ICommand? other)
    {
        return other is DeleteFileCommand deleteFileCommand && Equals(deleteFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is DeleteFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode(StringComparison.InvariantCulture);
    }
}
