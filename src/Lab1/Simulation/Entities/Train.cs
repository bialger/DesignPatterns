using Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class Train : IMovable
{
    private readonly Force _forceLimit;
    private readonly MaterialPointSimulator _point;

    public Train(Mass mass, Force forceLimit, Time simulationPrecision)
    {
        _point = new MaterialPointSimulator(mass, simulationPrecision);
        _forceLimit = forceLimit;
    }

    public Velocity ObjectVelocity => _point.PointVelocity;

    public Time ElementaryTime => _point.SimulationPrecision;

    public bool TryApplyForce(Force force)
    {
        if (force > _forceLimit || force < Force.Zero - _forceLimit)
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
}
