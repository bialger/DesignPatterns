using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public interface IMovable
{
    Velocity ObjectVelocity { get; }

    bool TryApplyForce(Force force);

    SimulationResult SimulateDistance(Coordinate distance);
}
