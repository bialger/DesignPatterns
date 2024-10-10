using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class Route
{
    private readonly IEnumerable<IRoutePart> _parts;
    private readonly Velocity _endSpeedLimit;

    public Route(IEnumerable<IRoutePart> parts, Velocity speedLimit)
    {
        _parts = parts;
        _endSpeedLimit = speedLimit;
    }

    public SimulationResult Simulate(IMovable movable)
    {
        var simulationTime = Time.FromSgsUnit(0);

        foreach (IRoutePart part in _parts)
        {
            SimulationResult result = part.SimulatePart(movable);

            if (result is SimulationResult.SimulationSuccess success)
            {
                simulationTime += success.SimulationTime;
            }
            else
            {
                return result;
            }
        }

        if (movable.GetVelocity() > _endSpeedLimit)
        {
            IErrorWriter writer = new SpeedLimitViolatedWriter("Speed limit violated on route");
            return new SimulationResult.SimulationFailure(writer);
        }

        return new SimulationResult.SimulationSuccess(simulationTime);
    }
}
