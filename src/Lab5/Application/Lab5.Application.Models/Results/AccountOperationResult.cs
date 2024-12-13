namespace Lab5.Application.Models.Results;

public record AccountOperationResult
{
    private AccountOperationResult() { }

    public sealed record Success() : AccountOperationResult;

    public sealed record InsufficientFunds() : AccountOperationResult;

    public sealed record InvalidAmount() : AccountOperationResult;

    public sealed record AccessDenied() : AccountOperationResult;
}