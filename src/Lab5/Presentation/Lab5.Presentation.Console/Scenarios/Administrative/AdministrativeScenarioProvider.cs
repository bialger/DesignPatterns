using Lab5.Application.Contracts.Administrative;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Administrative;

public class AdministrativeScenarioProvider<TFactory> : IScenarioProvider
    where TFactory : IScenarioFactory
{
    private readonly ICurrentSystemPasswordService _currentSystemPasswordService;
    private readonly TFactory _factory;

    public AdministrativeScenarioProvider(
        ICurrentSystemPasswordService currentSystemPasswordService,
        TFactory factory)
    {
        _currentSystemPasswordService = currentSystemPasswordService;
        _factory = factory;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentSystemPasswordService.CurrentSystemPassword is null)
        {
            scenario = null;

            return false;
        }

        scenario = _factory.CreateScenario();

        return true;
    }
}