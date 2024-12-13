using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Abstractions.Repositories;

public interface IHistoryRepository
{
    Task AddOperation(AccountOperation operation);

    IAsyncEnumerable<AccountOperation> FindOperationsByAccountId(long accountId);
}