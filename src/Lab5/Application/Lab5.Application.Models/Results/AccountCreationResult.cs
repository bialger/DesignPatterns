namespace Lab5.Application.Models.Results;

public abstract record AccountCreationResult
{
    private AccountCreationResult() { }

    public sealed record Success(long NewId) : AccountCreationResult;

    public sealed record AccessDenied() : AccountCreationResult;
}