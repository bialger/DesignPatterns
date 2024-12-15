namespace Lab5.Presentation.Console.Scenarios.Universal;

public class ExitScenario : IScenario
{
    public string Name => "Exit";

    public void Run()
    {
        Environment.Exit(0);
    }

    public class Factory : IScenarioFactory
    {
        public IScenario CreateScenario()
        {
            return new ExitScenario();
        }
    }
}