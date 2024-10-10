using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public interface IMovable
{
    bool TryApplyForce(Force force);

    Coordinate DoElementaryMovement();

    Velocity GetVelocity();

    Acceleration GetAcceleration();

    Time GetElementaryTime();
}
