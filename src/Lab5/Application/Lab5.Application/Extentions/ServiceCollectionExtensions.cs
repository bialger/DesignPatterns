using Lab5.Application.Accounts;
using Lab5.Application.Administrative;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Administrative;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Application.Extentions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IAccountService, AccountService>();
        collection.AddScoped<IAdministrativeService, AdministrativeService>();

        collection.AddScoped<ICurrentAccountService, CurrentAccountManager>();
        collection.AddScoped<ICurrentSystemPasswordService, CurrentSystemPasswordManager>();

        return collection;
    }
}