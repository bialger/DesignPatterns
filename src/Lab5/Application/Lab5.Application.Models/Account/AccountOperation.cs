namespace Lab5.Application.Models.Account;

public record AccountOperation(long AccountId, AccountOperationType OperationType, double Amount);