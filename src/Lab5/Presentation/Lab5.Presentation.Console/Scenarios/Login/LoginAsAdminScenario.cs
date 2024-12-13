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
        string password = AnsiConsole.Prompt(new TextPrompt<string>("Password").Secret());

        AdminLoginResult result = _administrativeService.Login(new SystemPassword(password));

        string message = result switch
        {
            AdminLoginResult.Success => "Successfully logged in as admin",
            AdminLoginResult.Failure => "Failed to log in as admin",
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };

        AnsiConsole.WriteLine(message);
        AnsiConsole.WriteLine("Press any key to continue...");
        AnsiConsole.Console.Input.ReadKey(true);
    }
}