using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Abstractions.Repositories;

public interface IHistoryRepository
{
    void AddOperation(AccountOperation operation);

    IEnumerable<AccountOperation> FindOperationsByAccountId(long accountId);
}