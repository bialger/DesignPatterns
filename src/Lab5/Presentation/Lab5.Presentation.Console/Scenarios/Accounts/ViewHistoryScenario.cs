using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class ViewHistoryScenario : IScenario
{
    private readonly IAccountService _accountService;

    public ViewHistoryScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "View history";

    public void Run()
    {
        HistoryViewResult result = _accountService.ViewHistory();

        if (result is HistoryViewResult.AccessDenied)
        {
            AnsiConsole.WriteLine("Access to history is denied.");
            AnsiConsole.WriteLine("Press any key to continue...");
            AnsiConsole.Console.Input.ReadKey(true);
            return;
        }

        IEnumerable<AccountOperation> history = ((HistoryViewResult.Success)result).Entries;

        if (!history.Any())
        {
            AnsiConsole.WriteLine("No history for this account.");
            AnsiConsole.WriteLine("Press any key to continue...");
            AnsiConsole.Console.Input.ReadKey(true);
            return;
        }

        AnsiConsole.WriteLine("History for this account:");

        foreach (AccountOperation operation in history)
        {
            AnsiConsole.WriteLine(operation.ToString());
        }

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
            return new ViewHistoryScenario(_accountService);
        }
    }
}