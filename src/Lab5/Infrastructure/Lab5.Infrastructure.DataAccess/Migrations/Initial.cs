using FluentMigrator;
using Itmo.Dev.Platform.Postgres.Migrations;

namespace Lab5.Infrastructure.DataAccess.Migrations;

[Migration(1, "Initial")]
public class Initial : SqlMigration
{
    protected override string GetUpSql(IServiceProvider serviceProvider) =>
    """
    create type public.operation_type as enum
    (
        'view_balance',
        'withdraw',
        'deposit'
    );
    
    create table public.system_passwords
    (
        system_password text not null
    );
    
    create table public.accounts
    (
        account_id bigint primary key generated always as identity,
        account_pin int not null,
        account_balance float not null
    );
    
    create table public.history 
    (
        operation_id bigint primary key generated always as identity,
        account_id bigint not null references accounts(account_id),
        operation_type operation_type not null,
        amount float not null
    );
    
    insert into public.system_passwords (system_password)
    values ('admin');
    """;

    protected override string GetDownSql(IServiceProvider serviceProvider) =>
    """
    drop table public.system_passwords;
    drop table public.accounts;
    drop table public.history;
    
    drop type public.operation_type;
    """;
}