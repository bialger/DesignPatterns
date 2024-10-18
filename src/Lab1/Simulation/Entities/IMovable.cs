using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public interface IMovable
{
    Velocity ObjectVelocity { get; }

    Time ElementaryTime { get; }

    bool TryApplyForce(Force force);

    Coordinate DoElementaryMovement();
}
