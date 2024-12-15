using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Universal;

public class UniversalScenarioProvider<TFactory> : IScenarioProvider
    where TFactory : IScenarioFactory, new()
{
    private readonly TFactory _factory;

    public UniversalScenarioProvider(TFactory factory)
    {
        _factory = factory;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        scenario = _factory.CreateScenario();

        return true;
    }
}