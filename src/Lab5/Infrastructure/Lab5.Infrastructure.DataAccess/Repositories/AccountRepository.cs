using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public AccountRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public bool TryAuthenticate(long accountId, int pin)
    {
        const string sql = """
                           select account_id
                           from public.accounts
                           where account_id = :accountId and account_pin = :pin;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("accountId", accountId)
            .AddParameter("pin", pin);

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read() && reader.HasRows;
    }

    public long? CreateAccount(int pin)
    {
        const string sql = """
                           insert into public.accounts (account_pin, account_balance)
                           values (:pin, 0)
                           returning account_id;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("pin", pin);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false || reader.HasRows is false)
        {
            return null;
        }

        return reader.GetInt64(0);
    }

    public void UpdateBalanceById(long accountId, double amount)
    {
        const string sql = """
                           update public.accounts
                           set account_balance = :newBalance
                           where account_id = :accountId;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("accountId", accountId)
            .AddParameter("newBalance", amount);

        command.ExecuteNonQuery();
    }

    public double? FindBalanceById(long accountId)
    {
        const string sql = """
                           select account_balance
                           from public.accounts
                           where account_id = :accountId;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("accountId", accountId);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false || reader.HasRows is false)
        {
            return null;
        }

        return reader.GetDouble(0);
    }

    private NpgsqlConnection GetNewConnection()
    {
        ValueTask<NpgsqlConnection> connectionTask = _connectionProvider.GetConnectionAsync(default);

        return connectionTask.IsCompleted ? connectionTask.Result : connectionTask.AsTask().GetAwaiter().GetResult();
    }
}