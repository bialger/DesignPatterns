using Lab5.Application.Contracts.Administrative;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Administrative;

public class CreateAccountScenario : IScenario
{
    private readonly IAdministrativeService _administrativeService;

    public CreateAccountScenario(IAdministrativeService administrativeService)
    {
        _administrativeService = administrativeService;
    }

    public string Name => "Create account";

    public void Run()
    {
        int pin = AnsiConsole.Ask<int>("Enter PIN:");

        AccountCreationResult result = _administrativeService.CreateAccount(pin);

        string message = result switch
        {
            AccountCreationResult.Success success => $"Account created successfully. Account ID: {success.NewId}",
            AccountCreationResult.AccessDenied => "Failed to create account.",
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };

        AnsiConsole.WriteLine(message);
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
            return new CreateAccountScenario(_administrativeService);
        }
    }
}