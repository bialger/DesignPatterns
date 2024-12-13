using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Administrative;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Login;

public class LoginAsUserScenarioProvider : IScenarioProvider
{
    private readonly ICurrentAccountService _currentAccountService;
    private readonly ICurrentSystemPasswordService _currentSystemPasswordService;
    private readonly IAccountService _accountService;

    public LoginAsUserScenarioProvider(
        ICurrentAccountService currentAccountService,
        ICurrentSystemPasswordService currentSystemPasswordService,
        IAccountService accountService)
    {
        _currentAccountService = currentAccountService;
        _currentSystemPasswordService = currentSystemPasswordService;
        _accountService = accountService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentAccountService.CurrentAccount is not null ||
            _currentSystemPasswordService.CurrentSystemPassword is not null)
        {
            scenario = null;

            return false;
        }

        scenario = new LoginAsUserScenario(_accountService);

        return true;
    }
}