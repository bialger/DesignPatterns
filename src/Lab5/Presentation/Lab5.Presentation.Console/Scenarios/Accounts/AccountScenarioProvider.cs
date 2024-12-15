using Lab5.Application.Contracts.Accounts;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class AccountScenarioProvider<TFactory> : IScenarioProvider
    where TFactory : IScenarioFactory
{
    private readonly ICurrentAccountService _currentAccountService;
    private readonly TFactory _factory;

    public AccountScenarioProvider(ICurrentAccountService currentAccountService, TFactory factory)
    {
        _currentAccountService = currentAccountService;
        _factory = factory;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentAccountService.CurrentAccount is null)
        {
            scenario = null;

            return false;
        }

        scenario = _factory.CreateScenario();

        return true;
    }
}