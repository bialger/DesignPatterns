namespace Lab5.Application.Models.Results;

public abstract record SystemPasswordUpdateResult
{
    private SystemPasswordUpdateResult() { }

    public sealed record Success() : SystemPasswordUpdateResult;

    public sealed record AccessDenied() : SystemPasswordUpdateResult;
}