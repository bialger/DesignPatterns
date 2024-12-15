using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Login;

public class LoginAsUserScenario : IScenario
{
    private readonly IAccountService _accountService;

    public LoginAsUserScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "Login as user";

    public void Run()
    {
        long accountId = AnsiConsole.Ask<long>("Enter account ID:");
        int pin = AnsiConsole.Prompt(new TextPrompt<int>("Enter PIN:").Secret());

        AccountLoginResult result = _accountService.Login(accountId, pin);

        string message = result switch
        {
            AccountLoginResult.Success => "Logged in successfully.",
            AccountLoginResult.Failure => "Login failed: account ID or PIN is incorrect.",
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
            return new LoginAsUserScenario(_accountService);
        }
    }
}