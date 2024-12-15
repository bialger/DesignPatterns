using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class DepositScenario : IScenario
{
    private readonly IAccountService _accountService;

    public DepositScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "Deposit money";

    public void Run()
    {
        double amount = AnsiConsole.Ask<double>("Enter amount to deposit:");

        AccountTransactionResult result = _accountService.Deposit(amount);

        string message = result switch
        {
            AccountTransactionResult.Success success => $"Deposited successfully.",
            AccountTransactionResult.InvalidAmount => "Failed to deposit money: invalid amount.",
            AccountTransactionResult.InsufficientFunds => "Failed to deposit money: insufficient funds.",
            AccountTransactionResult.AccessDenied => "Access denied.",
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
            return new DepositScenario(_accountService);
        }
    }
}