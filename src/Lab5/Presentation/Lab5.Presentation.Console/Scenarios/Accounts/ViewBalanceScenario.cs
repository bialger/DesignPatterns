using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class ViewBalanceScenario : IScenario
{
    private readonly IAccountService _accountService;

    public ViewBalanceScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "View balance";

    public void Run()
    {
        BalanceViewResult result = _accountService.ViewBalance();

        string message = result switch
        {
            BalanceViewResult.Success success => $"Balance of this account is {success.Balance} C.E.",
            BalanceViewResult.AccessDenied => "Access to balance is denied.",
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };

        AnsiConsole.WriteLine(message);
        AnsiConsole.WriteLine("Press any key to continue...");
        AnsiConsole.Console.Input.ReadKey(true);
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
            return new ViewBalanceScenario(_accountService);
        }
    }
}