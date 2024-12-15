namespace Lab5.Application.Models.Results;

public abstract record AccountLoginResult
{
    private AccountLoginResult() { }

    public sealed record Success() : AccountLoginResult;

    public sealed record Failure() : AccountLoginResult;
}