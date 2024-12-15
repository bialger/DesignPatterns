namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public abstract record DirectoryOperationResult
{
    private DirectoryOperationResult() { }

    public sealed record Success(string Result) : DirectoryOperationResult;

    public sealed record IsFileFailure() : DirectoryOperationResult;

    public sealed record NotExistsFailure() : DirectoryOperationResult;

    public sealed record AccessDeniedFailure() : DirectoryOperationResult;

    public sealed record UnknownFailure(string Message) : DirectoryOperationResult;
}