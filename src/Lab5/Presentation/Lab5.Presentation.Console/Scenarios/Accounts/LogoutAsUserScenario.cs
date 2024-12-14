using Lab5.Application.Contracts.Accounts;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class LogoutAsUserScenario : IScenario
{
    private readonly IAccountService _accountService;

    public LogoutAsUserScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "Logout as user";

    public void Run()
    {
        _accountService.Logout();
    }

    public class Factory : IScenarioFactory
    {
        private readonly IAccountService _accountService;

        public Factory(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IScenario CreateScenario()
        {
            return new LogoutAsUserScenario(_accountService);
        }
    }
}