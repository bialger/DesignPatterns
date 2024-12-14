using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.Accounts;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class SystemPasswordRepository : ISystemPasswordRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public SystemPasswordRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public bool CheckSystemPassword(SystemPassword password)
    {
        const string sql = """
                           select system_password
                           from public.system_passwords
                           where system_password = :password;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("password", password.ToString());

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read() && reader.HasRows;
    }

    public void ChangeSystemPassword(SystemPassword password)
    {
        const string sql = """
                           update public.system_passwords
                           set system_password = :password;
                           """;

        using NpgsqlConnection connection = GetNewConnection();

        using NpgsqlCommand command = new NpgsqlCommand(sql, connection)
            .AddParameter("password", password.ToString());

        command.ExecuteNonQuery();
    }

    private NpgsqlConnection GetNewConnection()
    {
        ValueTask<NpgsqlConnection> connectionTask = _connectionProvider.GetConnectionAsync(default);

        return connectionTask.IsCompleted ? connectionTask.Result : connectionTask.AsTask().GetAwaiter().GetResult();
    }
}