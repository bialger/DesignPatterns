using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public interface IMovable
{
    public bool TryApplyForce(Force force);

    public Coordinate DoElementaryMovement();

    public Velocity GetVelocity();

    public Acceleration GetAcceleration();

    public Time GetElementaryTime();
}
