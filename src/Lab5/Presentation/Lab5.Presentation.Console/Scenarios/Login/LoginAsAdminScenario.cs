using Lab5.Application.Contracts.Administrative;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Login;

public class LoginAsAdminScenario : IScenario
{
    private readonly IAdministrativeService _administrativeService;

    public LoginAsAdminScenario(IAdministrativeService administrativeService)
    {
        _administrativeService = administrativeService;
    }

    public string Name => "Login as admin";

    public void Run()
    {
        string password = AnsiConsole.Prompt(new TextPrompt<string>("Enter system password:").Secret());

        AdminLoginResult result = _administrativeService.Login(new SystemPassword(password));

        string message = result switch
        {
            AdminLoginResult.Success => "Successfully logged in as admin",
            AdminLoginResult.Failure => "Failed to log in as admin",
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };

        AnsiConsole.WriteLine(message);

        if (result is AdminLoginResult.Failure)
        {
            Environment.Exit(1);
        }

        AnsiConsole.WriteLine("Press any key to continue...");
        AnsiConsole.Console.Input.ReadKey(true);
    }

    public class Factory : IScenarioFactory
    {
        private readonly IAdministrativeService _administrativeService;

        public Factory(IAdministrativeService administrativeService)
        {
            _administrativeService = administrativeService;
        }

        public IScenario CreateScenario()
        {
            return new LoginAsAdminScenario(_administrativeService);
        }
    }
}