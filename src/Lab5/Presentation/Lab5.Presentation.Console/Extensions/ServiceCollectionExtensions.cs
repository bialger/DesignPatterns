using Lab5.Presentation.Console.Scenarios.Accounts;
using Lab5.Presentation.Console.Scenarios.Administrative;
using Lab5.Presentation.Console.Scenarios.Login;
using Lab5.Presentation.Console.Scenarios.Universal;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Presentation.Console.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentationConsole(this IServiceCollection collection)
    {
        collection.AddScoped<ScenarioRunner>();

        collection.AddScoped<LoginAsUserScenario.Factory>();
        collection.AddScoped<LoginAsAdminScenario.Factory>();
        collection.AddScoped<DepositScenario.Factory>();
        collection.AddScoped<WithdrawScenario.Factory>();
        collection.AddScoped<ViewBalanceScenario.Factory>();
        collection.AddScoped<ViewHistoryScenario.Factory>();
        collection.AddScoped<LogoutAsUserScenario.Factory>();
        collection.AddScoped<CreateAccountScenario.Factory>();
        collection.AddScoped<LogoutAsAdminScenario.Factory>();
        collection.AddScoped<UpdateSystemPasswordScenario.Factory>();
        collection.AddScoped<ExitScenario.Factory>();

        collection.AddScoped<IScenarioProvider, LoginScenarioProvider<LoginAsUserScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, LoginScenarioProvider<LoginAsAdminScenario.Factory>>();

        collection.AddScoped<IScenarioProvider, AccountScenarioProvider<DepositScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AccountScenarioProvider<WithdrawScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AccountScenarioProvider<ViewBalanceScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AccountScenarioProvider<ViewHistoryScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AccountScenarioProvider<LogoutAsUserScenario.Factory>>();

        collection.AddScoped<IScenarioProvider, AdministrativeScenarioProvider<CreateAccountScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AdministrativeScenarioProvider<UpdateSystemPasswordScenario.Factory>>();
        collection.AddScoped<IScenarioProvider, AdministrativeScenarioProvider<LogoutAsAdminScenario.Factory>>();

        collection.AddScoped<IScenarioProvider, UniversalScenarioProvider<ExitScenario.Factory>>();

        return collection;
    }
}