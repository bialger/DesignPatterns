using FluentMigrator;
using Itmo.Dev.Platform.Postgres.Migrations;

namespace Lab5.Infrastructure.DataAccess.Migrations;

[Migration(1, "Initial")]
public class Initial : SqlMigration
{
    protected override string GetUpSql(IServiceProvider serviceProvider) =>
    """
    create type operation_type as enum
    (
        'ViewBalance',
        'Withdraw',
        'Deposit'
    );
    
    create table system_passwords
    (
        system_password text not null
    );
    
    create table accounts
    (
        account_id bigint primary key generated always as identity,
        account_pin int not null,
        account_balance double not null
    );
    
    create table history 
    (
        operation_id bigint primary key generated always as identity,
        account_id bigint not null references accounts(account_id),
        operation_type operation_type not null,
        amount double not null
    );
    
    insert into system_passwords (system_password)
    values ('admin');
    """;

    protected override string GetDownSql(IServiceProvider serviceProvider) =>
    """
    drop table system_passwords;
    drop table accounts;
    drop table history;
    
    drop type operation_type;
    """;
}