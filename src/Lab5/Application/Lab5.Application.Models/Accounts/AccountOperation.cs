namespace Lab5.Application.Models.Accounts;

public record AccountOperation(long AccountId, AccountOperationType OperationType, double Amount);