using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class Station : IRoutePart
{
    private readonly Velocity _speedLimit;
    private readonly Time _waitingTime;

    public Station(Velocity speedLimit, Time waitingTime)
    {
        _speedLimit = speedLimit;
        _waitingTime = waitingTime;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        if (movable.ObjectVelocity > _speedLimit)
        {
            IErrorWriter writer = new SpeedLimitViolatedWriter("Speed limit violated on station: " + movable.ObjectVelocity + " is more than " + _speedLimit);
            return new SimulationResult.SimulationFailure(writer);
        }

        return new SimulationResult.SimulationSuccess(_waitingTime);
    }
}
