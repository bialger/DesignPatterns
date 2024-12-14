using Lab5.Application.Contracts.Administrative;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Administrative;

public class UpdateSystemPasswordScenario : IScenario
{
    private readonly IAdministrativeService _administrativeService;

    public UpdateSystemPasswordScenario(IAdministrativeService administrativeService)
    {
        _administrativeService = administrativeService;
    }

    public string Name => "Update system password";

    public void Run()
    {
        string password = AnsiConsole.Prompt(new TextPrompt<string>("Enter new system password:").Secret());

        SystemPasswordUpdateResult result = _administrativeService.UpdateSystemPassword(new SystemPassword(password));

        string message = result switch
        {
            SystemPasswordUpdateResult.Success => "System password updated successfully.",
            SystemPasswordUpdateResult.AccessDenied => "Access denied.",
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
            return new UpdateSystemPasswordScenario(_administrativeService);
        }
    }
}