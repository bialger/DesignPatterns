namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public record DirectoryOperationResult
{
    private DirectoryOperationResult() { }

    public record Success(string Result) : DirectoryOperationResult;

    public record IsFileFailure() : DirectoryOperationResult;

    public record NotExistsFailure() : DirectoryOperationResult;

    public record AccessDeniedFailure() : DirectoryOperationResult;

    public record UnknownFailure(string Message) : DirectoryOperationResult;
}