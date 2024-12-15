using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

public abstract record ConnectionResult
{
    private ConnectionResult() { }

    public sealed record Success(IFileSystem FileSystem) : ConnectionResult;

    public sealed record IsFileFailure() : ConnectionResult;

    public sealed record NotExistsFailure() : ConnectionResult;

    public sealed record AccessDeniedFailure() : ConnectionResult;

    public sealed record UnknownFailure(string Message) : ConnectionResult;
}