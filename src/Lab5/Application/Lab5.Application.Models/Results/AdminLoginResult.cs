namespace Lab5.Application.Models.Results;

public abstract record AdminLoginResult
{
    private AdminLoginResult() { }

    public sealed record Success() : AdminLoginResult;

    public sealed record Failure() : AdminLoginResult;
}