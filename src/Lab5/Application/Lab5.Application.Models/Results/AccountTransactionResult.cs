namespace Lab5.Application.Models.Results;

public record AccountTransactionResult
{
    private AccountTransactionResult() { }

    public sealed record Success() : AccountTransactionResult;

    public sealed record InsufficientFunds() : AccountTransactionResult;

    public sealed record InvalidAmount() : AccountTransactionResult;

    public sealed record AccessDenied() : AccountTransactionResult;
}