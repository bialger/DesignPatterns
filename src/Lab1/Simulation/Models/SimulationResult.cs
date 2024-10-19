using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public abstract record SimulationResult
{
    private SimulationResult() { }

    public sealed record SimulationSuccess(Time SimulationTime) : SimulationResult;

    public sealed record SimulationFailure(IErrorWriter ErrorWriter) : SimulationResult;
}
