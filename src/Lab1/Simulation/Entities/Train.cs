using Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class Train : IMovable
{
    private readonly Velocity _speedLimit;
    private readonly MaterialPointSimulator _point;

    public Train(Mass mass, Velocity speedLimit, Time simulationPrecision)
    {
        _point = new MaterialPointSimulator(mass, simulationPrecision);
        _speedLimit = speedLimit;
    }

    public bool TryApplyForce(Force force)
    {
        if (_point.GetPointVelocity() > _speedLimit)
        {
            return false;
        }

        _point.ApplyForce(force);
        return true;
    }

    public Coordinate DoElementaryMovement()
    {
        return _point.DoElementaryMovement();
    }

    public Velocity GetVelocity()
    {
        return _point.GetPointVelocity();
    }

    public Acceleration GetAcceleration()
    {
        return _point.GetPointAcceleration();
    }

    public Time GetElementaryTime()
    {
        return _point.SimulationPrecision;
    }
}
