namespace Lab5.Application.Models.Accounts;

public record AccountOperation(long AccountId, AccountOperationType OperationType, double Amount)
{
    public override string ToString()
    {
        return $"Account ID: {AccountId}, Operation Type: {OperationType}, Amount: {Amount}";
    }
}