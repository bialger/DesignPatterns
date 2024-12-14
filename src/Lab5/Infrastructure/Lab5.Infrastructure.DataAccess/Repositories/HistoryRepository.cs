using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.Accounts;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class HistoryRepository : IHistoryRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public HistoryRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public void AddOperation(AccountOperation operation)
    {
        const string sql = """
                           insert into public.history (account_id, operation_type, amount)
                           values (:accountId, cast(:operationType as public.operation_type), :amount);
                           """;

        NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("accountId", operation.AccountId)
            .AddParameter("operationType", operation.OperationType.ToString())
            .AddParameter("amount", operation.Amount);

        command.ExecuteNonQuery();
    }

    public IEnumerable<AccountOperation> FindOperationsByAccountId(long accountId)
    {
        const string sql = """
                           select operation_type, amount
                           from public.history
                           where account_id = :accountId;
                           """;

        NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("accountId", accountId);

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return new AccountOperation(
                accountId,
                Enum.Parse<AccountOperationType>(reader.GetString(0)),
                reader.GetDouble(1));
        }
    }

    private NpgsqlConnection GetNewConnection()
    {
        ValueTask<NpgsqlConnection> connectionTask = _connectionProvider.GetConnectionAsync(default);

        return connectionTask.IsCompleted ? connectionTask.Result : connectionTask.AsTask().GetAwaiter().GetResult();
    }
}