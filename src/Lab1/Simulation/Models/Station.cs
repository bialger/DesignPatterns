using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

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
        if (movable.GetVelocity() > _speedLimit)
        {
            IErrorWriter writer = new SpeedLimitViolatedWriter("Speed limit violated on station: " + movable.GetVelocity() + " is more than " + _speedLimit);
            return new SimulationResult.SimulationFailure(writer);
        }

        return new SimulationResult.SimulationSuccess(_waitingTime);
    }
}
