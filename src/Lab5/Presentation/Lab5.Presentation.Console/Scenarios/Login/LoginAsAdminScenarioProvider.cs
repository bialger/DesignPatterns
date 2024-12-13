using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Administrative;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Login;

public class LoginAsAdminScenarioProvider : IScenarioProvider
{
    private readonly ICurrentAccountService _currentAccountService;
    private readonly ICurrentSystemPasswordService _currentSystemPasswordService;
    private readonly IAdministrativeService _administrativeService;

    public LoginAsAdminScenarioProvider(
        ICurrentAccountService currentAccountService,
        ICurrentSystemPasswordService currentSystemPasswordService,
        IAdministrativeService administrativeService)
    {
        _currentAccountService = currentAccountService;
        _currentSystemPasswordService = currentSystemPasswordService;
        _administrativeService = administrativeService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentAccountService.CurrentAccount is not null ||
            _currentSystemPasswordService.CurrentSystemPassword is not null)
        {
            scenario = null;

            return false;
        }

        scenario = new LoginAsAdminScenario(_administrativeService);

        return true;
    }
}