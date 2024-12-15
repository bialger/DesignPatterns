namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public abstract record FileOperationResult
{
    private FileOperationResult() { }

    public sealed record Success(string Result) : FileOperationResult;

    public sealed record IsDirectoryFailure() : FileOperationResult;

    public sealed record NotExistsFailure() : FileOperationResult;

    public sealed record AccessDeniedFailure() : FileOperationResult;

    public sealed record UnknownFailure(string Message) : FileOperationResult;
}