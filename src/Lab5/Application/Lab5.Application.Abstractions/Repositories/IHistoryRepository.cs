using Lab5.Application.Models.Account;

namespace Lab5.Application.Abstractions.Repositories;

public interface IHistoryRepository
{
    Task AddOperation(AccountOperation operation);

    IAsyncEnumerable<AccountOperation> FindOperationsByAccountId(long accountId);
}