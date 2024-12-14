using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Accounts;

public class WithdrawScenario : IScenario
{
    private readonly IAccountService _accountService;

    public WithdrawScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "Withdraw money";

    public void Run()
    {
        double amount = AnsiConsole.Ask<double>("Enter amount to withdraw:");

        AccountTransactionResult result = _accountService.Withdraw(amount);

        string message = result switch
        {
            AccountTransactionResult.Success => "Withdrawal successful.",
            AccountTransactionResult.InsufficientFunds => "Withdrawal failed: insufficient funds.",
            AccountTransactionResult.InvalidAmount => "Withdrawal failed: invalid amount.",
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
            return new WithdrawScenario(_accountService);
        }
    }
}