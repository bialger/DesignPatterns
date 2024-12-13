namespace Lab5.Application.Models.Results;

public abstract record BalanceViewResult
{
    private BalanceViewResult() { }

    public sealed record Success(double Balance) : BalanceViewResult;

    public sealed record AccessDenied() : BalanceViewResult;
}