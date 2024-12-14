using Lab5.Application.Contracts.Administrative;

namespace Lab5.Presentation.Console.Scenarios.Administrative;

public class LogoutAsAdminScenario : IScenario
{
    private readonly IAdministrativeService _administrativeService;

    public LogoutAsAdminScenario(IAdministrativeService administrativeService)
    {
        _administrativeService = administrativeService;
    }

    public string Name => "Logout as admin";

    public void Run()
    {
        _administrativeService.Logout();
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
            return new LogoutAsAdminScenario(_administrativeService);
        }
    }
}