using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Administrative;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Login;

public class LoginScenarioProvider<TFactory> : IScenarioProvider
    where TFactory : IScenarioFactory
{
    private readonly ICurrentAccountService _currentAccountService;
    private readonly ICurrentSystemPasswordService _currentSystemPasswordService;
    private readonly TFactory _factory;

    public LoginScenarioProvider(
        ICurrentAccountService currentAccountService,
        ICurrentSystemPasswordService currentSystemPasswordService,
        TFactory factory)
    {
        _currentAccountService = currentAccountService;
        _currentSystemPasswordService = currentSystemPasswordService;
        _factory = factory;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentAccountService.CurrentAccount is not null ||
            _currentSystemPasswordService.CurrentSystemPassword is not null)
        {
            scenario = null;

            return false;
        }

        scenario = _factory.CreateScenario();

        return true;
    }
}