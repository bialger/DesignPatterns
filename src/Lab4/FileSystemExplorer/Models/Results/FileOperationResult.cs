namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public record FileOperationResult
{
    private FileOperationResult() { }

    public record Success(string Result) : FileOperationResult;

    public record IsDirectoryFailure() : FileOperationResult;

    public record NotExistsFailure() : FileOperationResult;

    public record AccessDeniedFailure() : FileOperationResult;

    public record UnknownFailure(string Message) : FileOperationResult;
}